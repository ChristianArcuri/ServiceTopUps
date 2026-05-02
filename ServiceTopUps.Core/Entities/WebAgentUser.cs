using System;
namespace ServiceTopUps.Core.Entities
{
    public class WebAgentUser
    {
        public int WebAgentUserId { get; set; }
        public string WebAgentUserName { get; set; }
        public string WebAgentUserCellPhone { get; set; }
        public int? WebAgentyUserLanguageId { get; set; }
        public string RegistrationIPAddress { get; set; }
        public string RegistrationState { get; set; }
        public DateTime? Created { get; set; }
        public int? SenderId { get; set; }
        public bool? IsEmployee { get; set; }
        public char? UserStatus { get; set; }
        public int? StsUserKBA { get; set; }
        public string AuthyId { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public int? StsRegDataValidResult { get; set; }
        public int? LogChangeInfoId { get; set; }
        public bool? AlreadyCustomer { get; set; }
        public int? PartnerId { get; set; }
        public int? ChannelId { get; set; }
        public string PartnerClientId { get; set; }
        public string UserPassword { get; set; }
        public string Salt { get; set; }
        public DateTime PasswordExpiration { get; set; }
        public int FailedLoginAttempts { get; set; }
        public DateTime? LastFailedLoginAttempt { get; set; }
        public bool IsLockedOut { get; set; }
        public string FacebookId { get; set; }
        public string RegFirstName { get; set; }
        public string RegLastName1 { get; set; }
        public string RegLastName2 { get; set; }
        public bool RegNoLastName2 { get; set; }
        public int? SameSenderId { get; set; }
        public string RegLoyaltyCardNumber { get; set; }
        public string RegPinNumber { get; set; }
        public int? RegCreatedFromDeviceId { get; set; }
        public DateTime? UserStatusDate { get; set; }
        public bool GrantAccessToWA { get; set; }
        public bool GrantAccessToConsumerApp { get; set; }
        public string AppleId { get; set; }
        public bool? TermsAndConditions { get; set; }
        public DateTime? TermsAndConditionsAcceptedOn { get; set; }
        public bool? AllowBiometricsAuth { get; set; }
        public DateTime? BiometricsAuthEnrolledOn { get; set; }
        public bool? IsPhoneNumberVerified { get; set; }
        public bool? IsEnrolledInLoyalty { get; set; }
        public bool? IsPayroll { get; set; }
        public bool? IsGPR { get; set; }
    }

}

