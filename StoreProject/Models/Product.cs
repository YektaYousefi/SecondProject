using System.ComponentModel.DataAnnotations;

namespace StoreProject.Models
{
    public class Product
    {
        //Id, Name , Description, Price

        [Key]
        public int ProductId { get; set; }

        [Display(Name = "نام کتاب")]
        [Required(ErrorMessage = "{0} را وارد کنید")]
        [DataType(DataType.MultilineText)]
        public string ProductName { get; set; }


        [Required(ErrorMessage = "{0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمیتواند بیشتر از {1} باشد")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [Display(Name = "قیمت")]
        public int Price { get; set; }






    }
}
