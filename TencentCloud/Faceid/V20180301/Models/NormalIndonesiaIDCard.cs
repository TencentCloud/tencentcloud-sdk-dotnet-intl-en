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

    public class NormalIndonesiaIDCard : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseNumber")]
        public string LicenseNumber{ get; set; }

        /// <summary>
        /// Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullName")]
        public string FullName{ get; set; }

        /// <summary>
        /// Birthplace/Date of birth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthday")]
        public string Birthday{ get; set; }

        /// <summary>
        /// Sex
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public string Sex{ get; set; }

        /// <summary>
        /// Blood type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BloodType")]
        public string BloodType{ get; set; }

        /// <summary>
        /// Address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FormattedAddress")]
        public string FormattedAddress{ get; set; }

        /// <summary>
        /// Street
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Street")]
        public string Street{ get; set; }

        /// <summary>
        /// Village
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Village")]
        public string Village{ get; set; }

        /// <summary>
        /// Region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// Religious belief
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Religion")]
        public string Religion{ get; set; }

        /// <summary>
        /// Marital status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaritalStatus")]
        public string MaritalStatus{ get; set; }

        /// <summary>
        /// Occupation
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Occupation")]
        public string Occupation{ get; set; }

        /// <summary>
        /// Nationality
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nationality")]
        public string Nationality{ get; set; }

        /// <summary>
        /// Validity period of the ID card
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DueDate")]
        public string DueDate{ get; set; }

        /// <summary>
        /// Issue date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssuedDate")]
        public string IssuedDate{ get; set; }

        /// <summary>
        /// Province
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Province")]
        public string Province{ get; set; }

        /// <summary>
        /// city
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public string City{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LicenseNumber", this.LicenseNumber);
            this.SetParamSimple(map, prefix + "FullName", this.FullName);
            this.SetParamSimple(map, prefix + "Birthday", this.Birthday);
            this.SetParamSimple(map, prefix + "Sex", this.Sex);
            this.SetParamSimple(map, prefix + "BloodType", this.BloodType);
            this.SetParamSimple(map, prefix + "FormattedAddress", this.FormattedAddress);
            this.SetParamSimple(map, prefix + "Street", this.Street);
            this.SetParamSimple(map, prefix + "Village", this.Village);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "Religion", this.Religion);
            this.SetParamSimple(map, prefix + "MaritalStatus", this.MaritalStatus);
            this.SetParamSimple(map, prefix + "Occupation", this.Occupation);
            this.SetParamSimple(map, prefix + "Nationality", this.Nationality);
            this.SetParamSimple(map, prefix + "DueDate", this.DueDate);
            this.SetParamSimple(map, prefix + "IssuedDate", this.IssuedDate);
            this.SetParamSimple(map, prefix + "Province", this.Province);
            this.SetParamSimple(map, prefix + "City", this.City);
        }
    }
}

