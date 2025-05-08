using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Process.Models {
    internal class ProductView {
        public int sku;
        public string name;
        public string manufacturer;
        public float priceInclVAT;
        public float priceExclVAT;
        public int[] size;
        public float weight;
        public string color;
        public string desc;
        public string shortDesc;
        public string categories;
        public DateTime dateAdded;
        public ProductView(int sku,
                       string name,
                       string manufacturer,
                       float priceInclVAT,
                       float priceExclVAT,
                       int[] size,
                       float weight,
                       string color,
                       string desc,
                       string shortDesc,
                       string categories,
                       DateTime dateAdded
                       ) {
            this.sku = sku;
            this.name = name;
            this.manufacturer = manufacturer;
            this.priceInclVAT = priceInclVAT;
            this.priceExclVAT = priceExclVAT;
            this.size = size;
            this.weight = weight;
            this.color = color;
            this.desc = desc;
            this.shortDesc = shortDesc;
            this.categories = categories;
            this.dateAdded = dateAdded;
        }
    }
}
