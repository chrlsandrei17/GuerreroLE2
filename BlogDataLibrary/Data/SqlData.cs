using BlogDataLibrary.DataBase;
using System;
using System.Collections.Generic;
using System.Text;

private ISqlDataAccess _db;
private const string connectionStringName = "SqlDb";

public SqlData(ISqlDataAccess db)
{
    _db = db;
}