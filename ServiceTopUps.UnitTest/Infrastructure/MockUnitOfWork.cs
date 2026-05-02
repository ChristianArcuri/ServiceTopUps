using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.DataAccess.WireSecurity;
using ServiceTopUps.Core.Application.DataAccess.WireTransac;
using ServiceTopUps.Core.Application.Request;

namespace ServiceTopUps.UnitTest.Infrastructure
{
    public class MockUnitOfWork : IUnitOfWork
    {
        public ISwitchChannelRepository SwitchChannelRepository { get; }

        public IWebAgentPartnerRepository WebAgentPartnerRepository { get; }

        public IWebApiMessageRepository WebApiMessageRepository { get; }

        public IReceiversRepository ReceiversRepository { get; }

        public IProvidersRepository ProvidersRepository { get; }

        public IProductsRepository ProductsRepository { get; }

        public IAgenciesRepository AgenciesRepository { get; }

        public ITransactionsRepository TransactionsRepository { get; }

        public IConfigParamRepository ConfigParamRepository { get; }

        public IRecipientsRepository RecipientsRepository { get; }

        public ISendersRepository SendersRepository { get; }

        public ICountriesRepository CountriesRepository { get; }

        public IUserPaymentMethodInfoRepository UserPaymentMethodInfoRepository { get; }

        public IWebAgentUsersRepository WebAgentUsersRepository { get; }

        public MockUnitOfWork(ServiceFactory serviceFactory)
        {
            WebAgentPartnerRepository = serviceFactory.GetInstance<IWebAgentPartnerRepository>();
            SwitchChannelRepository = serviceFactory.GetInstance<ISwitchChannelRepository>();
            WebApiMessageRepository = serviceFactory.GetInstance<IWebApiMessageRepository>();
            ReceiversRepository = serviceFactory.GetInstance<IReceiversRepository>();
            ProvidersRepository = serviceFactory.GetInstance<IProvidersRepository>();
            ProductsRepository = serviceFactory.GetInstance<IProductsRepository>();
            AgenciesRepository = serviceFactory.GetInstance<IAgenciesRepository>();
            TransactionsRepository = serviceFactory.GetInstance<ITransactionsRepository>();
            ConfigParamRepository = serviceFactory.GetInstance<IConfigParamRepository>();
            RecipientsRepository = serviceFactory.GetInstance<IRecipientsRepository>();
            SendersRepository = serviceFactory.GetInstance<ISendersRepository>();
            CountriesRepository = serviceFactory.GetInstance<ICountriesRepository>();
            UserPaymentMethodInfoRepository = serviceFactory.GetInstance<IUserPaymentMethodInfoRepository>();
            WebAgentUsersRepository = serviceFactory.GetInstance<IWebAgentUsersRepository>();
        }

        public void Commit()
        {
        }

        public void Rollback()
        {

        }
    }
}

