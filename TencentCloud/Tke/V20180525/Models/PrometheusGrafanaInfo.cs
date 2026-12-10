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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class PrometheusGrafanaInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Whether it is enabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// Domain name. It will be effective only when the public network access is enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// The private network or public network address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// Whether the public network access is enabled.
        /// `close`: the public network access is not enabled
        /// `opening`: the public network access is being enabled
        /// `open`: the public network access is enabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Internet")]
        public string Internet{ get; set; }

        /// <summary>
        /// The user name of the grafana admin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminUser")]
        public string AdminUser{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "Internet", this.Internet);
            this.SetParamSimple(map, prefix + "AdminUser", this.AdminUser);
        }
    }
}

