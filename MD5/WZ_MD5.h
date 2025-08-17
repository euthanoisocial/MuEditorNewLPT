
#ifdef MD5_EXPORTS
#define MD5_API __declspec(dllexport)
#else
#define MD5_API __declspec(dllimport)
#endif

extern "C" MD5_API void MD5_WZ_HASH(char * inputStr, char * accountStr, BYTE * output);
