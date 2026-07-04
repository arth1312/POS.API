using System;
using System.Collections.Generic;

namespace POS.Models
{
    public class ProductDropdownResponse
    {
        public int Id { get; set; }
        public Guid PublicId { get; set; }
        public string Name { get; set; }
        public string ProductType { get; set; }
    }

    public class ProductRecipeRequest
    {
        public Guid FinishProductPublicId { get; set; }
        public List<ProductRecipeItem> RawMaterials { get; set; }
    }

    public class ProductRecipeItem
    {
        public int RawMaterialID { get; set; }
        public decimal Quantity { get; set; }
        public int UnitID { get; set; }
    }

    public class ProductRecipeResponse
    {
        public int RecipeID { get; set; }
        public int RawMaterialID { get; set; }
        public string RawMaterialName { get; set; }
        public decimal Quantity { get; set; }
        public int UnitID { get; set; }
        public string UnitName { get; set; }
    }
}
