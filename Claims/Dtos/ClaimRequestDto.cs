namespace Portal.Claims.Dtos
{
    /// <summary>
    /// </summary>
    public class ClaimRequestDto
    {
        /// <summary>
        ///     Principal Member Business Partner Number
        /// </summary>
        public long PrincipalMemberBPN { get; set; }

        /// <summary>
        ///     Beneficiary's BusinessPartnerNumber
        /// </summary>
        public long BeneficiaryBPN { get; set; }
    }
}