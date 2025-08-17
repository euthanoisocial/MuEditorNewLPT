#include "stdafx.h"
#include "WZ_MD5.h"
#include "..\..\Util\MD5.h"

DWORD MakeAccountKey(char * account) // OK
{
	int size = strlen(account);

	DWORD key = 0;

	for (int n = 0; n < size; n++)
	{
		key += account[n] + 17;
	}

	return ((key + ((10 - size) * 17)) % 256);
}

void MD5_WZ_HASH(char * inputStr, char * accountStr, BYTE * output)
{
	MD5 MD5Hash;
	MD5Hash.MD5_EncodeKeyVal(inputStr, (char*)output, MakeAccountKey(accountStr));
	return;
}
