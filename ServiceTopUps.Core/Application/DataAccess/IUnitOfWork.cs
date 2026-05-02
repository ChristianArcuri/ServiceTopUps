using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.DataAccess.WireSecurity;
using ServiceTopUps.Core.Application.DataAccess.WireTransac;

namespace ServiceTopUps.Core.Application.DataAccess
{
    public interface IUnitOfWork
    {
        ISwitchChannelRepository SwitchChannelRepository { get; }
        IWebAgentPartnerRepository WebAgentPartnerRepository { get; }
        IWebApiMessageRepository WebApiMessageRepository { get; }
        IReceiversRepository ReceiversRepository { get; }
        IProvidersRepository ProvidersRepository { get; }
        IProductsRepository ProductsRepository { get; }
        ICountriesRepository CountriesRepository { get; }
        IAgenciesRepository AgenciesRepository { get; }
        IConfigParamRepository ConfigParamRepository { get; }
        ITransactionsRepository TransactionsRepository { get; }
        IRecipientsRepository RecipientsRepository { get; }
        ISendersRepository SendersRepository { get; }
        IUserPaymentMethodInfoRepository UserPaymentMethodInfoRepository { get; }
        IWebAgentUsersRepository WebAgentUsersRepository { get; }

        void Commit();
        void Rollback();
	}
}

