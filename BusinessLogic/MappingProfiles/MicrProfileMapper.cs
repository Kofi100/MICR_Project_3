using AutoMapper;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    // Mapper class for MicrProfile
    public class MicrProfileMapper : Profile
    {
        // Constructor
        public MicrProfileMapper()
        {
            CreateMap<RegionViewModel, Region>(); // Map RegionViewModel to Region
            CreateMap<StatusViewModel, Status>();  // Map StatusViewModel to Status
            CreateMap<NumberOfLeafletViewModel, NumberOfLeaflet>(); // Map NumberOfLeafletViewModel to NumberOfLeaflet
            CreateMap<TransactionCodeViewModel, TransactionCode>(); //  Map TransactionCodeViewModel to TransactionCode
            CreateMap<CurrencyViewModel, Currency>(); //Map CurrencyViewModel to Currency
            CreateMap<AccountTypeViewModel, AccountType>(); //Map AccountTypeViewModel to AccountType
            CreateMap<BookTypeViewModel, BookType>(); //Map BookTypeViewModel to BookType 
            CreateMap<UserProfileViewModel, UserProfile>();//Map UserProfileViewModel to UserProfile
		}
    }
}