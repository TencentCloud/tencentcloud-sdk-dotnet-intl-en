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

namespace TencentCloud.Gaap.V20180529.Models
{
    using System.Collections.Generic;

    public class DescribeRuleRealServersResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Quantity of origin servers that can be bound
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public ulong? TotalCount{ get; set; }

        /// <summary>
        /// Information list of origin servers that can be bound
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServerSet")]
        public RealServer[] RealServerSet{ get; set; }

        /// <summary>
        /// Quantity of bound origin servers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindRealServerTotalCount")]
        public ulong? BindRealServerTotalCount{ get; set; }

        /// <summary>
        /// Bound origin server information list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindRealServerSet")]
        public BindRealServer[] BindRealServerSet{ get; set; }

        /// <summary>
        /// The unique request ID, which is returned for each request. RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "RealServerSet.", this.RealServerSet);
            this.SetParamSimple(map, prefix + "BindRealServerTotalCount", this.BindRealServerTotalCount);
            this.SetParamArrayObj(map, prefix + "BindRealServerSet.", this.BindRealServerSet);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

