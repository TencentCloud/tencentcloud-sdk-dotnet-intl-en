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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class L4ProxyRemoteAuth : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// L4 remote authentication switch. Valid values:
        /// <li>on: Enable;</li>
        /// <li>off: Disable.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// Remote authentication service address, in the format of domain/ip:port, such as example.auth.com:8888.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// Default origin-pull behavior based on L4 forwarding rules after remote authentication service inaccessibility. Valid values:
        /// <li>reject: Block and deny access;</li>
        /// <li>allow: Allow access.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerFaultyBehavior")]
        public string ServerFaultyBehavior{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "ServerFaultyBehavior", this.ServerFaultyBehavior);
        }
    }
}

