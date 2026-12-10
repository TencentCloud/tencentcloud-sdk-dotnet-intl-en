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

    public class InternationalIDPassport : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Passport ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseNumber")]
        public string LicenseNumber{ get; set; }

        /// <summary>
        /// Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullName")]
        public string FullName{ get; set; }

        /// <summary>
        /// Last name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Surname")]
        public string Surname{ get; set; }

        /// <summary>
        /// Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GivenName")]
        public string GivenName{ get; set; }

        /// <summary>
        /// Date of birth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthday")]
        public string Birthday{ get; set; }

        /// <summary>
        /// Gender (F: female, M: male).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public string Sex{ get; set; }

        /// <summary>
        /// Validity period.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateOfExpiration")]
        public string DateOfExpiration{ get; set; }

        /// <summary>
        /// Issuing country
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssuingCountry")]
        public string IssuingCountry{ get; set; }

        /// <summary>
        /// Country region code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NationalityCode")]
        public string NationalityCode{ get; set; }

        /// <summary>
        /// MRZ Code sequence in the first row at the bottom
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassportCodeFirst")]
        public string PassportCodeFirst{ get; set; }

        /// <summary>
        /// MRZ Code sequence in the second line from the bottom
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassportCodeSecond")]
        public string PassportCodeSecond{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LicenseNumber", this.LicenseNumber);
            this.SetParamSimple(map, prefix + "FullName", this.FullName);
            this.SetParamSimple(map, prefix + "Surname", this.Surname);
            this.SetParamSimple(map, prefix + "GivenName", this.GivenName);
            this.SetParamSimple(map, prefix + "Birthday", this.Birthday);
            this.SetParamSimple(map, prefix + "Sex", this.Sex);
            this.SetParamSimple(map, prefix + "DateOfExpiration", this.DateOfExpiration);
            this.SetParamSimple(map, prefix + "IssuingCountry", this.IssuingCountry);
            this.SetParamSimple(map, prefix + "NationalityCode", this.NationalityCode);
            this.SetParamSimple(map, prefix + "PassportCodeFirst", this.PassportCodeFirst);
            this.SetParamSimple(map, prefix + "PassportCodeSecond", this.PassportCodeSecond);
        }
    }
}

