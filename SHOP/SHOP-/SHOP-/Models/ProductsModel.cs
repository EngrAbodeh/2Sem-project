using System;
using System.Collections.Generic;

namespace SHOP.Models;

public class ProductsModel
{
    public  List<ProductModel> productsList { get; set; }
   
    
    public ProductsModel(/*List<ProductsModel> productsList*/)
    {
        
    }

   
    
   
    public List<ProductModel> GetSampleProducts()
    {
        List<ProductModel> L = new List<ProductModel>();
        L.Add(new ProductModel(
            "123343434",
            "Gaming Laptop",
            "Alienware",
            2000,
            1800,
            "Black",
            "Kskouuus.com",
            "This is a short description of the product.",
            "This is a long description of the product.",
            2,
            10,
            5,
            20));
        L.Add(new ProductModel(
            "223343431",
            "Office Monitor",
            "Alienware",
            2000,
            1800,
            "Black",
            "Kskouuus.com",
            "This is a short description of the product.",
            "This is a long description of the product.",
            2,
            10,
            5,
            20));
        L.Add(new ProductModel(
            "323343431",
            "RGB Chair",
            "Alienware",
            2000,
            1800,
            "Black",
            "Kskouuus.com",
            "This is a short description of the product.",
            "This is a long description of the product.",
            2,
            10,
            5,
            20));
        

        return L;
    }
}