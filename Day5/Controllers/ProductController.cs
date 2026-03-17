using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Day5.Controllers
{
    public class ProductController : Controller
    {
        // GET: ProductController
        public ActionResult Index()
        {
            //cau lenh de ghep dl 2 bang voi nhau
            var data = from p in Data.SeedData.Products
                       join c in Data.SeedData.Categories on p.CategoryId equals c.CategoryId
                       select new Models.ProductViewModel
              
                       {
                           ProductId = p.ProductId,
                           ProductName = p.ProductName,
                           Price = p.Price,
                           CategoryName = c.CategoryName
                       };
            return View(data);
        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);
            var category = Data.SeedData.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            var productViewModel = new Models.ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                CategoryName = category.CategoryName
            };

            return View(productViewModel);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(Data.SeedData.Categories, "CategoryId", "CategoryName");

            return View();
        }


        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Models.Product newProduct)
        {
            if (ModelState.IsValid)
            {
                newProduct.ProductId = Day5.Data.SeedData.Products.Max(p => p.ProductId) + 1;//Tu dong tang 1

                Data.SeedData.Products.Add(newProduct);//Them san pham moi vao danh sach san pham

                return RedirectToAction(nameof(Index));//Chuyen huong ve trang danh sach san pham sau khi them moi thanh cong
            }
            //Neu du lieu khong hop le, hien thi lai form tao san pham va truyen lai danh sach danh muc de nguoi dung chon lai
            //ViewBag.CategoryId = new SelectList(Data.SeedData.Categories, "CategoryId", "CategoryName", newProduct.CategoryId);

            return View(newProduct);//Truyen lai doi tuong san pham moi de hien thi lai form va bao loi neu co loi xay ra trong qua trinh tao san pham moi

        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = Day5.Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);//Tim san pham can chinh sua theo id
            if (product == null)//Neu khong tim thay san pham, tra ve trang loi 404 Not Found
            {
                return NotFound();
            }
                ViewBag.CategoryId = new SelectList(Data.SeedData.Categories, "CategoryId", "CategoryName", product.CategoryId);


                return View(product);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Models.Product editProduct)
        {
            if (ModelState.IsValid)
            {

                var existingProduct = Day5.Data.SeedData.Products.FirstOrDefault(p => p.ProductId == editProduct.ProductId);//Tim san pham can chinh sua theo id
                if (existingProduct == null)
                {
                    return NotFound();
                }
                existingProduct.ProductName = editProduct.ProductName;
                existingProduct.Price = editProduct.Price;
                existingProduct.CategoryId = editProduct.CategoryId;
                return RedirectToAction(nameof(Index));
            }
            return View(editProduct);
            
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);//Tim san pham can xoa theo id
            if (product == null)//Neu khong tim thay san pham, tra ve trang loi 404 Not Found
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: ProductController/Delete/5
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);//Tim san pham can xoa theo id
            if (product == null)//Neu ko tim thay san pham, hien thi 404
            {
                return NotFound();
            }
            Data.SeedData.Products.Remove(product);//Xoa san pham khoi danh sach san pham
            return RedirectToAction(nameof(Index));
        }
    }
}
