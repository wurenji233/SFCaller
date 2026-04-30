#include "pch.h"
using namespace std;

vector<string> students;
bool isInitialized = false;
string FilePath;

random_device rd; // 随机数生成器
mt19937 mt(rd());
minstd_rand minstd(rd());
ranlux24 ranlux(rd());
knuth_b knuth(rd());
uniform_int_distribution<> dist(0, 0);
wstring ErrorMsg = L"ERROR:Not Initialized";


static string WideCharToString(const wchar_t* wstr, UINT codePage = CP_ACP)
{
    if (!wstr) return std::string();

    // 获取所需缓冲区大小（包含终结符）
    int size_needed = WideCharToMultiByte(codePage, 0, wstr, -1, NULL, 0, NULL, NULL);
    if (size_needed <= 0) return string();

    string result;
    result.resize(size_needed); // 包含终结符位置

    int converted = WideCharToMultiByte(codePage, 0, wstr, -1, &result[0], size_needed, NULL, NULL);
    if (converted == 0) return string();

    // 移除末尾的显式 NUL
    if (!result.empty() && result.back() == '\0') result.pop_back();
    return result;
}

//检查#的语法，语法错误返回true，否则返回false
static bool HashSyntaxCheck(const string& input)
{
    string str = input;
    auto ith = str.begin(), ite = str.end();
    while ((ith = find(ith, ite, '#')) != ite)
    {
        unsigned int count = 0;
        while (ith + count != ite && *(ith + count) == '#') ++count;
        for (auto it = ith - min(count, (ith - str.begin()));
            it != ith;
            ++it)
        {
            if (*it == '\x1E' || *it == '#')
                return true;
            *it = '\x1E';
        }
        for (auto it = ith + count,
            itl = ith + count + min(count, (str.end() - (ith + count)));
            it != itl;
            ++it)
        {
            if (*it == '\x1E' || *it == '#')
                return true;
            *it = '\x1E';
        }
        ith += count + min(count, str.end() - (ith + count));
    }
    return false;
}

EXPORT_DLL void SaveList()
{
    if (isInitialized&&filesystem::exists(FilePath))
    {
        ofstream file(FilePath);
        for (auto& name : students)
        {
            file << name << endl;
        }
        file.close();
    }
}


EXPORT_DLL int RandomImport(const wchar_t* filepathW)
{
    SaveList();
    students.clear(); // 清空学生名单
    isInitialized = false;
    FilePath = WideCharToString(filepathW, CP_ACP);
    ifstream file(FilePath);

    if (!file) {
		FilePath = "";
        return 0x3F000001;
    }
    unordered_set<string> ImportHashSet;
    string line;
    while (getline(file, line))
    {

        if (students.size() >= students.max_size()) {
            file.close();
            return 0x3F000002;
        }

        line.erase(0, line.find_first_not_of(" \t\n\r"));
        line.erase(line.find_last_not_of(" \t\n\r") + 1);

        if (line.empty() || ImportHashSet.find(line) != ImportHashSet.end()) continue;

        if (HashSyntaxCheck(line))
        {
            file.close();
            return 0x3F0000A4;
        }
        students.push_back(line);
    }
    file.close();

    // 检查名单是否为空
    if (students.size()<=3) {
        return 0x3F000003;
    }

    isInitialized = true;
    return 0;
}

EXPORT_DLL int RandomInit(const wchar_t* filepathW)
{
	dist = uniform_int_distribution<>(INT_MIN, INT_MAX);
    string InitFilePath = WideCharToString(filepathW, CP_ACP);
    int randnum = 0;
    fstream file(InitFilePath+".txt",ios::in);

    if (!file) {
        return 0x5F0000A1;
    }
    unordered_set<string> ImportHashSet;
    list<pair<string,int>> InitList;
    string line;
    while (getline(file, line))
    {

        if (InitList.size() >= InitList.max_size()) {
            file.close();
            return 0x5F0000A2;
        }

        line.erase(0, line.find_first_not_of(" \t\n\r"));
        line.erase(line.find_last_not_of(" \t\n\r") + 1);

        if (line.empty() || ImportHashSet.find(line) != ImportHashSet.end()) continue;
        if (HashSyntaxCheck(line))
        {
            file.close();
			return 0x5F0000A4;
        }
		randnum = dist(rd);
        auto it = InitList.begin(), ite = InitList.end();
        while (it != ite && it->second < randnum) ++it;
        InitList.insert(it,make_pair(line, randnum));
    }
    file.close();
    file.clear();

	file.open(InitFilePath+".profile.txt", ios::out | ios::trunc);
    if(!file)
		return 0x5F0000A3;
    for(auto &p:InitList) {
        file << p.first << endl;
	}
    file.close();
	remove((InitFilePath + ".txt").c_str());
    return 0;
}



//点名器函数
//random_type: 0-random_device , 1-mt19937 , 2-minstd_rand , 3-ranlux24 , 4-knuth_b
//is_writeback: 0-不回写名单，1-写回名单
EXPORT_DLL BSTR SimpleRandom(const int number,const int random_type,const int rate_percent,const int is_writeback)
{
    if (!isInitialized)
    {
        return SysAllocString(ErrorMsg.c_str());
    }

    int PoolSize = static_cast<int>(students.size() * (100 - rate_percent) / 100);
    if (PoolSize < 2) PoolSize = 2;
    dist = uniform_int_distribution<>(0, PoolSize - 1);

    string output = "", line = "";
    // 随机抽取学生
    for (size_t i = 0; i < number; i++)
    {
        int randomIndex = 0;
        switch (random_type)
        {
        case 0: randomIndex = dist(rd); break;
		default: //范围外的值，默认使用mt19937
		case 1: randomIndex = dist(mt); break;
        case 2: randomIndex = dist(minstd); break;
        case 3: randomIndex = dist(ranlux); break;
        case 4: randomIndex = dist(knuth);
        }

        string randomstu = students[randomIndex];
        if (i != 0)
        {
            if (line.size() + randomstu.size() >= 29)
            {
                output += line + "\n";
                line = "";
            }
            else
				line += "\x1F";
        }
        line += randomstu;
		students.erase(students.begin() + randomIndex); // 从名单中移除已抽取的学生
		students.push_back(randomstu); // 将抽取的学生重新加入名单末尾
    }
    output += line + "\n";
    if (output.empty()) {
        return SysAllocString(L"MissingNo.");
    }
    int required = MultiByteToWideChar(CP_ACP, 0, output.c_str(), -1, NULL, 0);
    if (required == 0) {
        return SysAllocString(L"Fail to convert");
    }
    std::wstring woutput;
    woutput.resize(required);
    MultiByteToWideChar(CP_ACP, 0, output.c_str(), -1, &woutput[0], required);
    if (!woutput.empty() && woutput.back() == L'\0') woutput.pop_back();
	if (is_writeback != 0) SaveList();
    return SysAllocString(woutput.c_str());
}


EXPORT_DLL int GetIsInitializedInt()
{
    return isInitialized ? 1 : 0;
}

EXPORT_DLL BSTR GetFilePath()
{
    int required = MultiByteToWideChar(CP_ACP, 0, FilePath.c_str(), -1, NULL, 0);
    if (required == 0) {
        return SysAllocString(L"Fail to convert");
    }
    std::wstring wfilepath;
    wfilepath.resize(required);
    MultiByteToWideChar(CP_ACP, 0, FilePath.c_str(), -1, &wfilepath[0], required);
    if (!wfilepath.empty() && wfilepath.back() == L'\0') wfilepath.pop_back();
	return SysAllocString(wfilepath.c_str());
}