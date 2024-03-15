using Csharp_MVC_WebSite.DBTool;
using Csharp_MVC_WebSite.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Csharp_MVC_WebSite.Service
{
    public class MemberService
    {
        private SqlDbHelper _dbHelper;

        public MemberService()
        {

            if (_dbHelper == null) {

                string connstr = ConfigurationManager.AppSettings["connectString"];
                    _dbHelper = new SqlDbHelper(connstr);
            }

        }

        public async Task<List<MemberBean>> getMemberList() {
            string sql = "select * from memberbean";
            DataTable dt = await _dbHelper.getDataTableAsync(sql);
            List<MemberBean> list = new List<MemberBean>();
            foreach(DataRow dr in dt.Rows) { 
                var member = new MemberBean();
                member.SetValueFromDataRow(member,dr);
                list.Add(member);
            }
            return list;
             //return await _dbHelper.getDataTableAsync(sql);
                
        
        } 
    }
}