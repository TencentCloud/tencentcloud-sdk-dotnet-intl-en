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

    public class GetNFCResultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Unique ID returned by the frontend NFC SDK
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NFCToken")]
        public string NFCToken{ get; set; }

        /// <summary>
        /// Identity card number / passport number / Hong Kong and Macao travel permit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdNum")]
        public string IdNum{ get; set; }

        /// <summary>
        /// Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Base64 value of the portrait photo
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Picture")]
        public string Picture{ get; set; }

        /// <summary>
        /// Date of birth (format: YYYYMMDD)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BirthDate")]
        public string BirthDate{ get; set; }

        /// <summary>
        /// Validity start time of the document (format: YYYYMMDD)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginTime")]
        public string BeginTime{ get; set; }

        /// <summary>
        /// Document validity end time (format: YYYYMMDD)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// Address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// Ethnicity
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nation")]
        public string Nation{ get; set; }

        /// <summary>
        /// Sex
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public string Sex{ get; set; }

        /// <summary>
        /// English name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnName")]
        public string EnName{ get; set; }

        /// <summary>
        /// Issuing authority
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SigningOrganization")]
        public string SigningOrganization{ get; set; }

        /// <summary>
        /// Nationality
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nationality")]
        public string Nationality{ get; set; }

        /// <summary>
        /// Country code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CountryCode")]
        public string CountryCode{ get; set; }

        /// <summary>
        /// Machine-readable code of the passport
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineReadCode")]
        public string MachineReadCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NFCToken", this.NFCToken);
            this.SetParamSimple(map, prefix + "IdNum", this.IdNum);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Picture", this.Picture);
            this.SetParamSimple(map, prefix + "BirthDate", this.BirthDate);
            this.SetParamSimple(map, prefix + "BeginTime", this.BeginTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "Nation", this.Nation);
            this.SetParamSimple(map, prefix + "Sex", this.Sex);
            this.SetParamSimple(map, prefix + "EnName", this.EnName);
            this.SetParamSimple(map, prefix + "SigningOrganization", this.SigningOrganization);
            this.SetParamSimple(map, prefix + "Nationality", this.Nationality);
            this.SetParamSimple(map, prefix + "CountryCode", this.CountryCode);
            this.SetParamSimple(map, prefix + "MachineReadCode", this.MachineReadCode);
        }
    }
}

