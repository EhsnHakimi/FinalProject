using Model.DomainModels;
using Model.ServiceModels;
using Service.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ProductApplicationService
    {
        private readonly ProductServiceModel _productServiceModel;

        public ProductApplicationService()
        {
            _productServiceModel = new ProductServiceModel();
        }

        #region [- GetAllProduct() -]
        public List<GetProductDto> GetAllProduct()
        {
            var p = _productServiceModel.SelectAll();
            var getProductDtos = new List<GetProductDto>();
            foreach (var item in p)
            {
                var getProductDto = new GetProductDto()
                {
                    Id = item.Id,
                    Title = item.Title,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                };
                getProductDtos.Add(getProductDto);
            }
            return getProductDtos;
        }
        #endregion

        #region [- Post() -]
        public void Post(PostProductDto postProductDto)
        {
            var product = new Product()
            {
                Title = postProductDto.Title,
                UnitPrice = postProductDto.UnitPrice,
                Quantity = postProductDto.Quantity,
            };
            _productServiceModel.Insert(product);
        }
        #endregion

        #region [- UpdateAllProduct() -]
        public void Update(UpdateProductDto updateProductDto)
        {
            var product = new Product()
            {
                Id = updateProductDto.Id,
                Title = updateProductDto.Title,
                UnitPrice = updateProductDto.UnitPrice,
                Quantity = updateProductDto.Quantity,
            };
            _productServiceModel.Update(product);
        }
        #endregion

        #region [- Delete() -]
        public void Delete(DeleteProductDto deleteProductDto)
        {
            var product = new Product()
            {
                Id = deleteProductDto.Id,
            };
            _productServiceModel.Delete(product);
        }
        #endregion

        #region [- ResetCounter() -]
        public void ResetCounter()
        {
            _productServiceModel.ResetCounter();
        }
        #endregion
    }
}
