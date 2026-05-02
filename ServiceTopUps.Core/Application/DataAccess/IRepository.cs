using System;
namespace ServiceTopUps.Core.Application.DataAccess
{
	public interface IRepository<T> where T : class
	{
		Task<IEnumerable<T>> GetList();
		Task<IEnumerable<T>> GetList(int id);
		Task<T> Get(int id);
	}
}

