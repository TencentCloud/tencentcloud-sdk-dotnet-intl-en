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

namespace TencentCloud.Ecm.V20190719.Models
{
    using System.Collections.Generic;

    public class ISPCounter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ISP name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderName")]
        public string ProviderName{ get; set; }

        /// <summary>
        /// Number of nodes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderNodeNum")]
        public long? ProviderNodeNum{ get; set; }

        /// <summary>
        /// Number of instances
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProvederInstanceNum")]
        public long? ProvederInstanceNum{ get; set; }

        /// <summary>
        /// Zone instance information structure array
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneInstanceInfoSet")]
        public ZoneInstanceInfo[] ZoneInstanceInfoSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProviderName", this.ProviderName);
            this.SetParamSimple(map, prefix + "ProviderNodeNum", this.ProviderNodeNum);
            this.SetParamSimple(map, prefix + "ProvederInstanceNum", this.ProvederInstanceNum);
            this.SetParamArrayObj(map, prefix + "ZoneInstanceInfoSet.", this.ZoneInstanceInfoSet);
        }
    }
}

