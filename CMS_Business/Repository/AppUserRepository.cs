using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.AspNetCore.Identity;
using CMS_DataAccess.Migrations;
using CMS_DataAccess.Dapper.DataDataAccess; // for ISqlDataAccess 

namespace CMS_Business.Repository
{
    /// <summary>
    /// This repository interface access AppUsers table
    /// </summary>
    public class AppUserRepository : IAppUserRepository
    {

        private readonly ISqlDataAccess _db;

        // ctr
        public AppUserRepository(ISqlDataAccess db) => _db = db;

        public async Task<IEnumerable<AppUser>> GetAll() =>
            await _db.LoadDataSQL<AppUser>(@"SELECT * FROM dbo.AppUser");

        public async Task<IEnumerable<AppUser>> Get(Guid aspNetUserId) =>
            await _db.LoadDataSQL<AppUser>(
                @"SELECT * FROM dbo.AppUser WHERE AspNetUserId = " + 
                aspNetUserId.ToString()
            );

    }



}
