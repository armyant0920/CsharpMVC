using Csharp_MVC_WebSite.DBTool;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.Mapping;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Csharp_MVC_WebSite.Service
{
    public class ImageService
    {

        private SqlDbHelper _dbHelper;
        public ImageService() {
            if (_dbHelper == null) {
                string connstr = ConfigurationManager.AppSettings["connectString"];

                _dbHelper = new SqlDbHelper(connstr);
            }
        }

        public async Task<byte[]> GetImage(int id) {

            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("imgid",id.ToString());
            string sql = @"select image from Image where imgid=@imgid";
            DataTable dt = await _dbHelper.getDataTableAsync(sql, dict);

            if(dt == null || dt.Rows.Count<=0 ) { 
            
                return null;
            }
            var imageData = dt.Rows[0]["image"];
            return (byte[])imageData;
            //using (MemoryStream ms = new MemoryStream((byte[])imageData)) { 
            //    Image image = Image.FromStream(ms);                             
            //}
           
        }


        public async Task<int> SaveImage(HttpPostedFileBase file) {

            try {
                if (file != null && file.ContentLength >= 0)
                {
                    byte[] imageData;
                    using (BinaryReader reader = new BinaryReader(file.InputStream))
                    {
                        imageData = reader.ReadBytes(file.ContentLength);

                    }
                    string filename = Path.GetFileName(file.FileName);
                    string sql =
                        @"insert into Image (filename,image) values(@filename,@image)";
                    Dictionary<string, object> dict = new Dictionary<string, object>();

                    dict.Add("filename", filename);
                    dict.Add("image", imageData);
                    //int result=await _dbHelper.ExecuteNonQueryAsync(sql, dict);
                    int imgid = await _dbHelper.ExecuteScalarAsync(sql, dict);
                    return imgid;
                    
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw ex;
            }
            return -1;
           
        
        }
    }
}