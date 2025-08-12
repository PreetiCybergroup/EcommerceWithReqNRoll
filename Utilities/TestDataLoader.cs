using Newtonsoft.Json;
using SpecflowDemo.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SpecflowDemo.Utilities
{
    public class TestDataLoader
    {
        //public static IList<string> LoadJson(string fileName)
        //{
        //    var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", fileName);


        //    var json = File.ReadAllText(path);
        //    var jsonData = JsonConvert.DeserializeObject<Products>(json);
        //    IList<string> _product = jsonData.product;
        //    return _product;
        //    //List<string> products = 
        //}

        public static IList<string> LoadJson(string fileName)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", fileName);
            var json = File.ReadAllText(path);

            var jsonData = JsonConvert.DeserializeObject<ProductModel>(json);
            return jsonData.Products;
        }

        //public static List<Products> GetProducts(string filePath)
        //{
        //    var jsonData = File.ReadAllText(filePath);
        //    return JsonConvert.DeserializeObject<List<Products>>(jsonData);
        //}
    }
}
