/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Ssl.V20191205.Models
{
    using System.Collections.Generic;

    public class SubmitCertificateInformationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Paid certificate id of materials to be submitted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateId")]
        public string CertificateId{ get; set; }

        /// <summary>
        /// This field is required. Generation method of CSR, valid values are:
        /// online: tencent cloud generates the CSR and private key based on the submitted parameter information and stores them encryptedly.
        /// parse: generate the CSR and private key by itself, and apply for a certificate by uploading the CSR.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CsrType")]
        public string CsrType{ get; set; }

        /// <summary>
        /// The content of the uploaded csr.
        /// If CsrType is parse, this field is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CsrContent")]
        public string CsrContent{ get; set; }

        /// <summary>
        /// The common name bound to the certificate. if a CSR is uploaded, the domain name must be consistent with the common name resolved from the CSR.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateDomain")]
        public string CertificateDomain{ get; set; }

        /// <summary>
        /// Other domain names bound to the certificate. not required for single domain and wildcard domain certificates. required for multiple domain names and multiple wildcard domain names.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainList")]
        public string[] DomainList{ get; set; }

        /// <summary>
        /// Private key password, which is currently only used for the password when generating jks and pfx format certificates; other formats of private key certificates are not encrypted.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyPassword")]
        public string KeyPassword{ get; set; }

        /// <summary>
        /// This field is required. Company name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationName")]
        public string OrganizationName{ get; set; }

        /// <summary>
        /// This field is required.  Department name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationDivision")]
        public string OrganizationDivision{ get; set; }

        /// <summary>
        /// This field is required. Company's detailed address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationAddress")]
        public string OrganizationAddress{ get; set; }

        /// <summary>
        /// This field is required.Country name such as CN.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationCountry")]
        public string OrganizationCountry{ get; set; }

        /// <summary>
        /// This field is required, which specifies the city where the company is located.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationCity")]
        public string OrganizationCity{ get; set; }

        /// <summary>
        /// This field is required, specifying the province where the company is located.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationRegion")]
        public string OrganizationRegion{ get; set; }

        /// <summary>
        /// Postal code of the organization
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostalCode")]
        public string PostalCode{ get; set; }

        /// <summary>
        /// This field is required, the company's fixed-line phone area code.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneAreaCode")]
        public string PhoneAreaCode{ get; set; }

        /// <summary>
        /// This field is required, the company's landline number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneNumber")]
        public string PhoneNumber{ get; set; }

        /// <summary>
        /// Certificate validation method. Validation types: DNS_AUTO = Automatic DNS validation (only supported for domains resolved by Tencent Cloud DNS with a normal resolution status), DNS = Manual DNS validation, FILE = File validation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifyType")]
        public string VerifyType{ get; set; }

        /// <summary>
        /// This field is required, manager name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminFirstName")]
        public string AdminFirstName{ get; set; }

        /// <summary>
        /// This field is required, the manager's surname.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminLastName")]
        public string AdminLastName{ get; set; }

        /// <summary>
        /// This field is required, the manager's mobile phone number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminPhoneNum")]
        public string AdminPhoneNum{ get; set; }

        /// <summary>
        /// This field is required, the manager's email address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminEmail")]
        public string AdminEmail{ get; set; }

        /// <summary>
        /// This field is required, the manager position.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminPosition")]
        public string AdminPosition{ get; set; }

        /// <summary>
        /// This field is required, the contact person name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContactFirstName")]
        public string ContactFirstName{ get; set; }

        /// <summary>
        /// This field is required, the contact person's surname.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContactLastName")]
        public string ContactLastName{ get; set; }

        /// <summary>
        /// This field is required, the contact person's email address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContactEmail")]
        public string ContactEmail{ get; set; }

        /// <summary>
        /// This field is required, the contact person's mobile phone number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContactNumber")]
        public string ContactNumber{ get; set; }

        /// <summary>
        /// This field is required, the contact person position.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContactPosition")]
        public string ContactPosition{ get; set; }

        /// <summary>
        /// Indicates whether it is a dv certificate. default value is false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDV")]
        public bool? IsDV{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CertificateId", this.CertificateId);
            this.SetParamSimple(map, prefix + "CsrType", this.CsrType);
            this.SetParamSimple(map, prefix + "CsrContent", this.CsrContent);
            this.SetParamSimple(map, prefix + "CertificateDomain", this.CertificateDomain);
            this.SetParamArraySimple(map, prefix + "DomainList.", this.DomainList);
            this.SetParamSimple(map, prefix + "KeyPassword", this.KeyPassword);
            this.SetParamSimple(map, prefix + "OrganizationName", this.OrganizationName);
            this.SetParamSimple(map, prefix + "OrganizationDivision", this.OrganizationDivision);
            this.SetParamSimple(map, prefix + "OrganizationAddress", this.OrganizationAddress);
            this.SetParamSimple(map, prefix + "OrganizationCountry", this.OrganizationCountry);
            this.SetParamSimple(map, prefix + "OrganizationCity", this.OrganizationCity);
            this.SetParamSimple(map, prefix + "OrganizationRegion", this.OrganizationRegion);
            this.SetParamSimple(map, prefix + "PostalCode", this.PostalCode);
            this.SetParamSimple(map, prefix + "PhoneAreaCode", this.PhoneAreaCode);
            this.SetParamSimple(map, prefix + "PhoneNumber", this.PhoneNumber);
            this.SetParamSimple(map, prefix + "VerifyType", this.VerifyType);
            this.SetParamSimple(map, prefix + "AdminFirstName", this.AdminFirstName);
            this.SetParamSimple(map, prefix + "AdminLastName", this.AdminLastName);
            this.SetParamSimple(map, prefix + "AdminPhoneNum", this.AdminPhoneNum);
            this.SetParamSimple(map, prefix + "AdminEmail", this.AdminEmail);
            this.SetParamSimple(map, prefix + "AdminPosition", this.AdminPosition);
            this.SetParamSimple(map, prefix + "ContactFirstName", this.ContactFirstName);
            this.SetParamSimple(map, prefix + "ContactLastName", this.ContactLastName);
            this.SetParamSimple(map, prefix + "ContactEmail", this.ContactEmail);
            this.SetParamSimple(map, prefix + "ContactNumber", this.ContactNumber);
            this.SetParamSimple(map, prefix + "ContactPosition", this.ContactPosition);
            this.SetParamSimple(map, prefix + "IsDV", this.IsDV);
        }
    }
}

