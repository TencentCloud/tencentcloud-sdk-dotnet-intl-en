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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class ProIspPlayCodeDataInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Country or region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CountryAreaName")]
        public string CountryAreaName{ get; set; }

        /// <summary>
        /// District.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProvinceName")]
        public string ProvinceName{ get; set; }

        /// <summary>
        /// ISP.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IspName")]
        public string IspName{ get; set; }

        /// <summary>
        /// Occurrences of 2xx error codes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code2xx")]
        public ulong? Code2xx{ get; set; }

        /// <summary>
        /// Occurrences of 3xx error codes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code3xx")]
        public ulong? Code3xx{ get; set; }

        /// <summary>
        /// Occurrences of 4xx error codes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code4xx")]
        public ulong? Code4xx{ get; set; }

        /// <summary>
        /// Occurrences of 5xx error codes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code5xx")]
        public ulong? Code5xx{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CountryAreaName", this.CountryAreaName);
            this.SetParamSimple(map, prefix + "ProvinceName", this.ProvinceName);
            this.SetParamSimple(map, prefix + "IspName", this.IspName);
            this.SetParamSimple(map, prefix + "Code2xx", this.Code2xx);
            this.SetParamSimple(map, prefix + "Code3xx", this.Code3xx);
            this.SetParamSimple(map, prefix + "Code4xx", this.Code4xx);
            this.SetParamSimple(map, prefix + "Code5xx", this.Code5xx);
        }
    }
}

