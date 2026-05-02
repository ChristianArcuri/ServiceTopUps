using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.DataAccess.WireSecurity;
using ServiceTopUps.Core.Application.DataAccess.WireTransac;
using ServiceTopUps.Core.Application.Request;

namespace ServiceTopUps.Persistence
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        public IWebAgentPartnerRepository WebAgentPartnerRepository { get; }
        public ISwitchChannelRepository SwitchChannelRepository { get; }
        public IWebApiMessageRepository WebApiMessageRepository { get; }
        public IReceiversRepository ReceiversRepository { get; }
        public IProvidersRepository ProvidersRepository { get; }
        public IProductsRepository ProductsRepository { get; }
        public ICountriesRepository CountriesRepository { get; }
        public IAgenciesRepository AgenciesRepository { get; }
        public ISendersRepository SendersRepository { get; }
        public ITransactionsRepository TransactionsRepository { get; }
        public IConfigParamRepository ConfigParamRepository { get; }
        public IRecipientsRepository RecipientsRepository { get; }
        public IUserPaymentMethodInfoRepository UserPaymentMethodInfoRepository { get; }
        public IWebAgentUsersRepository WebAgentUsersRepository { get; }

        readonly IWiresearchConnection _wiresearchConnection;
        readonly ITopUpsCatalogsConnection _topUpsCatalogsConnection;
        readonly ITopUpsTransactionalConnection _topUpsTransactionalConnection;
        readonly IWireTransacConnection _wireTransacConnection;
        readonly IWireSecurityConnection _wireSecurityConnection;

        public UnitOfWork(
            ServiceFactory serviceFactory)
        {
            WebAgentPartnerRepository = serviceFactory.GetInstance<IWebAgentPartnerRepository>();
            SwitchChannelRepository = serviceFactory.GetInstance<ISwitchChannelRepository>();
            WebApiMessageRepository = serviceFactory.GetInstance<IWebApiMessageRepository>();
            ReceiversRepository = serviceFactory.GetInstance<IReceiversRepository>();
            ProvidersRepository = serviceFactory.GetInstance<IProvidersRepository>();
            ProductsRepository = serviceFactory.GetInstance<IProductsRepository>();
            CountriesRepository = serviceFactory.GetInstance<ICountriesRepository>();
            AgenciesRepository = serviceFactory.GetInstance<IAgenciesRepository>();
            SendersRepository = serviceFactory.GetInstance<ISendersRepository>();
            TransactionsRepository = serviceFactory.GetInstance<ITransactionsRepository>();
            ConfigParamRepository = serviceFactory.GetInstance<IConfigParamRepository>();
            RecipientsRepository = serviceFactory.GetInstance<IRecipientsRepository>();
            SendersRepository = serviceFactory.GetInstance<ISendersRepository>();
            UserPaymentMethodInfoRepository = serviceFactory.GetInstance<IUserPaymentMethodInfoRepository>();
            WebAgentUsersRepository = serviceFactory.GetInstance<IWebAgentUsersRepository>();

            _wiresearchConnection = serviceFactory.GetInstance<IWiresearchConnection>();
            _wireTransacConnection = serviceFactory.GetInstance<IWireTransacConnection>();
            _topUpsCatalogsConnection = serviceFactory.GetInstance<ITopUpsCatalogsConnection>();
            _topUpsTransactionalConnection = serviceFactory.GetInstance<ITopUpsTransactionalConnection>();
            _wireSecurityConnection = serviceFactory.GetInstance<IWireSecurityConnection>();
        }
        public void Commit()
        {
            try
            {
                _wireTransacConnection.Commit();
                _wiresearchConnection.Commit();
                _topUpsCatalogsConnection.Commit();
                _topUpsTransactionalConnection.Commit();
                _wireSecurityConnection.Commit();

            }catch(Exception)
            {
                Rollback();
                throw;
            }
        }

        public void Rollback()
        {
            _wiresearchConnection.Rollback();
            _wireTransacConnection.Rollback();
            _topUpsCatalogsConnection.Rollback();
            _topUpsTransactionalConnection.Rollback();
            _wireSecurityConnection.Rollback();
        }

        public void Dispose()
        {
            _wiresearchConnection.Dispose();
            _wireTransacConnection.Dispose();
            _topUpsCatalogsConnection.Dispose();
            _topUpsTransactionalConnection.Dispose();
            _wireSecurityConnection.Dispose();
        }
    }
}

