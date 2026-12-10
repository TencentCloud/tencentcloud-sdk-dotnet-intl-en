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

namespace TencentCloud.Antiddos.V20200309.Models
{
    using System.Collections.Generic;

    public class AssociateDDoSEipLoadBalancerRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Anti-DDoS instance ID (only Anti-DDoS Advanced). For example, `bgpip-0000011x`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// EIP of the Anti-DDoS instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Eip")]
        public string Eip{ get; set; }

        /// <summary>
        /// ID of the CLB to bind, such as `lb-0000002i`. It can be queried in the console or obtained from `LoadBalancerId` returned by the `DescribeLoadBalancers` API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerID")]
        public string LoadBalancerID{ get; set; }

        /// <summary>
        /// Region of the CLB instance, such as `ap-hongkong`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerRegion")]
        public string LoadBalancerRegion{ get; set; }

        /// <summary>
        /// CLB private IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Eip", this.Eip);
            this.SetParamSimple(map, prefix + "LoadBalancerID", this.LoadBalancerID);
            this.SetParamSimple(map, prefix + "LoadBalancerRegion", this.LoadBalancerRegion);
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
        }
    }
}

