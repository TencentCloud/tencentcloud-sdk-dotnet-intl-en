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

    public class SingaporeIDCard : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Chinese Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChName")]
        [System.Obsolete]
        public string ChName{ get; set; }

        /// <summary>
        /// Chinese Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChineseName")]
        public string ChineseName{ get; set; }

        /// <summary>
        /// English name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnName")]
        [System.Obsolete]
        public string EnName{ get; set; }

        /// <summary>
        /// English name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullName")]
        public string FullName{ get; set; }

        /// <summary>
        /// Identity card number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        [System.Obsolete]
        public string ID{ get; set; }

        /// <summary>
        /// Identity number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseNumber")]
        public string LicenseNumber{ get; set; }

        /// <summary>
        /// Sex
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public string Sex{ get; set; }

        /// <summary>
        /// Country of birth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CountryOfBirth")]
        [System.Obsolete]
        public string CountryOfBirth{ get; set; }

        /// <summary>
        /// Country of birth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nationality")]
        public string Nationality{ get; set; }

        /// <summary>
        /// Birthday
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthday")]
        public string Birthday{ get; set; }

        /// <summary>
        /// Address (back field)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// Nationality (back field)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Race")]
        public string Race{ get; set; }

        /// <summary>
        /// Nric number (back field)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NRICCode")]
        public string NRICCode{ get; set; }

        /// <summary>
        /// Post number (back field)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostCode")]
        public string PostCode{ get; set; }

        /// <summary>
        /// Expires on (back field)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateOfExpiration")]
        public string DateOfExpiration{ get; set; }

        /// <summary>
        /// Issue date (field on the back)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateOfIssue")]
        public string DateOfIssue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChName", this.ChName);
            this.SetParamSimple(map, prefix + "ChineseName", this.ChineseName);
            this.SetParamSimple(map, prefix + "EnName", this.EnName);
            this.SetParamSimple(map, prefix + "FullName", this.FullName);
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "LicenseNumber", this.LicenseNumber);
            this.SetParamSimple(map, prefix + "Sex", this.Sex);
            this.SetParamSimple(map, prefix + "CountryOfBirth", this.CountryOfBirth);
            this.SetParamSimple(map, prefix + "Nationality", this.Nationality);
            this.SetParamSimple(map, prefix + "Birthday", this.Birthday);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "Race", this.Race);
            this.SetParamSimple(map, prefix + "NRICCode", this.NRICCode);
            this.SetParamSimple(map, prefix + "PostCode", this.PostCode);
            this.SetParamSimple(map, prefix + "DateOfExpiration", this.DateOfExpiration);
            this.SetParamSimple(map, prefix + "DateOfIssue", this.DateOfIssue);
        }
    }
}

