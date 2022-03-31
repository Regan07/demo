using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Linq;

namespace Avalia.Urdal.API.Services
{
    public class OfferServices : IOfferServices
    {
        private readonly IDBRepository<Offer> _offersRepository;
        private readonly IDBRepository<OfferOrderOverview> _offerOverviewRepository;
        private readonly IDBRepository<OfferProduct> _offerProductsRepository;

        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;

        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;

        public OfferServices(IDBRepository<Offer> offersRepository,
            IDBRepository<OfferOrderOverview> offerOverviewRepository,
            IDBRepository<OfferProduct> offerProductsRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IMapper mapper,
            IAuthServices authServices)
        {
            _mapper = mapper;
            _offersRepository = offersRepository;
            _offerOverviewRepository = offerOverviewRepository;
            _offerProductsRepository = offerProductsRepository;

            _ordersRepository = ordersRepository;
            _orderProductsRepository = orderProductsRepository;
            _orderOverviewRepository = orderOverviewRepository;

            _authServices = authServices;
        }

        public Order CreateOrderFromOffer(int offerId, int nextOrderNumber)
        {
            var offerObj = _offersRepository.GetById(offerId);
            if(offerObj == null)
            {
                return null;
            }

            Order order = new Order();
            order.Number = nextOrderNumber;
            order.Status = Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED;
            if(offerObj.Customer_Id != null)
            {
                order.CustomerId = offerObj.Customer_Id ?? 0;
            }

            order.Your_Reference = offerObj.Your_Reference;
            order.Description = offerObj.Description;
            order.OfferId = offerObj.Id;

            order = _ordersRepository.Add(order);

            //need to copy the orderproducts && orderoverviews
            var offerProducts = _offerProductsRepository.GetMultiple(x => x.OrderId == offerId);
            var offerOverviews = _offerOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
            foreach (var item in offerProducts)
            {
                var offerOverviewObj = offerOverviews.FirstOrDefault(x => x.Entry_Id == item.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                if(offerOverviewObj != null)
                {
                    var orderProduct = _mapper.Map<OrderProduct>(item);
                    orderProduct.Id = 0;
                    orderProduct.OrderId = order.Id;
                    orderProduct = _orderProductsRepository.Add(orderProduct);

                    //add overview
                    var orderOverview = _mapper.Map<OrderOverview>(offerOverviewObj);
                    orderOverview.Id = 0;
                    orderOverview.Order_Id = order.Id;
                    orderOverview.Entry_Id = orderProduct.Id;
                    orderOverview.Tripletex_Id = null;
                    orderOverview.Tripletex_Url = null;
                    orderOverview.Created_On = DateTime.Now;
                    var userId = _authServices.GetUserId();
                    orderOverview.Created_By = userId;
                    orderOverview.Modified_By = userId;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview = _orderOverviewRepository.Add(orderOverview);
                }
            }

            //update orderid in offer
            offerObj.OrderId = order.Id;
            _offersRepository.Update(offerObj);

            return order;
        }
    }
}
