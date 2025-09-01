using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;
using Produtos.Models;

namespace Produtos.Controllers
{
 
        public class ProductController : Controller
        {
            private static List<Product> _products = new List<Product>();

            public IActionResult Index()
            {
                var produtosOrdenados = _products.OrderBy(p => p.Name).ToList();

           

            return View(produtosOrdenados);
        }

            public IActionResult Details(int id)
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    return NotFound();

                return View(product);
            }

            public IActionResult Create()
            {
                return View();
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Create(Product product)
            {
                try
                {
                    if (ModelState.IsValid)
                    {
                        if (_products.Any(p => p.Id == product.Id))
                            ModelState.AddModelError("", "Já existe um produto com esse Id.");

                        if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Length < 3 || product.Name.Length > 100)
                            ModelState.AddModelError("", "O nome deve ter entre 3 e 100 caracteres.");

                        if (product.Price < 0)
                            ModelState.AddModelError("", "O preço não pode ser negativo.");

                        if (product.Stock < 0)
                            ModelState.AddModelError("", "O estoque não pode ser negativo.");

                        if (!ModelState.IsValid)
                            return View(product);

                        product.Id = _products.Select(p => p.Id).DefaultIfEmpty(0).Max() + 1;
                        product.Active = true;

                        _products.Add(product);
                        return RedirectToAction("Index");
                    }
                }
                catch
                {
                    ModelState.AddModelError("", "Erro ao cadastrar produto.");
                }

                return View(product);
            }

            public IActionResult Edit(int id)
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    return NotFound();

                return View(product);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Edit(Product product)
            {
                if (ModelState.IsValid)
                {
                    var existing = _products.FirstOrDefault(p => p.Id == product.Id);
                    if (existing == null)
                        return NotFound();

                    if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Length < 3 || product.Name.Length > 100)
                        ModelState.AddModelError("", "O nome deve ter entre 3 e 100 caracteres.");

                    if (product.Price < 0)
                        ModelState.AddModelError("", "O preço não pode ser negativo.");

                    if (product.Stock < 0)
                        ModelState.AddModelError("", "O estoque não pode ser negativo.");

                    if (product.Stock == 0 && product.Active)
                        ModelState.AddModelError("", "Não é permitido atualizar produto ativo com estoque 0.");

                    if (!ModelState.IsValid)
                        return View(product);

                    _products.Remove(existing);
                    _products.Add(product);

                    return RedirectToAction("Index");
                }

                return View(product);
            }

            public IActionResult Delete(int id)
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    return NotFound();

                return View(product);
            }
        public IActionResult GetByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return View("Index", _products.OrderBy(p => p.Name).ToList());
            }

            var produtosFiltrados = _products
                .Where(p => p.Category.Equals(category, System.StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Name)
                .ToList();

            return View("Index", produtosFiltrados);
        }

        [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public IActionResult DeleteConfirmed(int id)
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    return NotFound();

                _products.Remove(product);
                return RedirectToAction("Index");
            }
        }

    }


