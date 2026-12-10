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

namespace TencentCloud.Faceid.V20180301.Models
{
    using System.Collections.Generic;

    public class NormalThailandIDCard : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Identity number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseNumber")]
        public string LicenseNumber{ get; set; }

        /// <summary>
        /// Thai name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullName")]
        public string FullName{ get; set; }

        /// <summary>
        /// English name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastName")]
        public string LastName{ get; set; }

        /// <summary>
        /// English name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstName")]
        public string FirstName{ get; set; }

        /// <summary>
        /// English birth date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthday")]
        public string Birthday{ get; set; }

        /// <summary>
        /// Address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FormattedAddress")]
        public string FormattedAddress{ get; set; }

        /// <summary>
        /// Expiration date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationDate")]
        public string ExpirationDate{ get; set; }

        /// <summary>
        /// English birth date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssuedDate")]
        public string IssuedDate{ get; set; }

        /// <summary>
        /// Serial number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistrationNumber")]
        public string RegistrationNumber{ get; set; }

        /// <summary>
        /// Religious belief
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Religion")]
        public string Religion{ get; set; }

        /// <summary>
        /// Date of birth in Thai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThaiBirthday")]
        public string ThaiBirthday{ get; set; }

        /// <summary>
        /// Expiration date in Thai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThaiExpirationDate")]
        public string ThaiExpirationDate{ get; set; }

        /// <summary>
        /// Date of issue in Thai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThaiIssueDate")]
        public string ThaiIssueDate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LicenseNumber", this.LicenseNumber);
            this.SetParamSimple(map, prefix + "FullName", this.FullName);
            this.SetParamSimple(map, prefix + "LastName", this.LastName);
            this.SetParamSimple(map, prefix + "FirstName", this.FirstName);
            this.SetParamSimple(map, prefix + "Birthday", this.Birthday);
            this.SetParamSimple(map, prefix + "FormattedAddress", this.FormattedAddress);
            this.SetParamSimple(map, prefix + "ExpirationDate", this.ExpirationDate);
            this.SetParamSimple(map, prefix + "IssuedDate", this.IssuedDate);
            this.SetParamSimple(map, prefix + "RegistrationNumber", this.RegistrationNumber);
            this.SetParamSimple(map, prefix + "Religion", this.Religion);
            this.SetParamSimple(map, prefix + "ThaiBirthday", this.ThaiBirthday);
            this.SetParamSimple(map, prefix + "ThaiExpirationDate", this.ThaiExpirationDate);
            this.SetParamSimple(map, prefix + "ThaiIssueDate", this.ThaiIssueDate);
        }
    }
}

