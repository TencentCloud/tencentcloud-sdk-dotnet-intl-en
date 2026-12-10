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

    public class PhilippinesUMID : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Last name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Surname")]
        public string Surname{ get; set; }

        /// <summary>
        /// Middle name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MiddleName")]
        public string MiddleName{ get; set; }

        /// <summary>
        /// Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GivenName")]
        public string GivenName{ get; set; }

        /// <summary>
        /// Address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public string Sex{ get; set; }

        /// <summary>
        /// Birthday
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthday")]
        public string Birthday{ get; set; }

        /// <summary>
        /// Address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// crn code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CRN")]
        public string CRN{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Surname", this.Surname);
            this.SetParamSimple(map, prefix + "MiddleName", this.MiddleName);
            this.SetParamSimple(map, prefix + "GivenName", this.GivenName);
            this.SetParamSimple(map, prefix + "Sex", this.Sex);
            this.SetParamSimple(map, prefix + "Birthday", this.Birthday);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "CRN", this.CRN);
        }
    }
}

