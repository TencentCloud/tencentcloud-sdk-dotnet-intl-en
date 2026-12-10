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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ProxyGroupRwInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Consistency type: eventual - final consistency, global - global consistency, session - session consistency</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsistencyType")]
        public string ConsistencyType{ get; set; }

        /// <summary>
        /// <p>Consistency timeout</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsistencyTimeOut")]
        public long? ConsistencyTimeOut{ get; set; }

        /// <summary>
        /// <p>Weight mode: system - system-assigned, custom - custom</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeightMode")]
        public string WeightMode{ get; set; }

        /// <summary>
        /// <p>Whether fault migration is enabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailOver")]
        public string FailOver{ get; set; }

        /// <summary>
        /// <p>Whether to automatically add a read-only instance. yes: add automatically; no: do not add automatically</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoAddRo")]
        public string AutoAddRo{ get; set; }

        /// <summary>
        /// <p>Instance weight array</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceWeights")]
        public ProxyInstanceWeight[] InstanceWeights{ get; set; }

        /// <summary>
        /// <p>Whether to enable read-write node. yes: enable, no: disable</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenRw")]
        public string OpenRw{ get; set; }

        /// <summary>
        /// <p>Read-write attribute. Available values: READWRITE, READONLY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RwType")]
        public string RwType{ get; set; }

        /// <summary>
        /// <p>Transaction split</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransSplit")]
        public bool? TransSplit{ get; set; }

        /// <summary>
        /// <p>Connection mode. Available values: balance, nearby</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessMode")]
        public string AccessMode{ get; set; }

        /// <summary>
        /// <p>Whether to treat the libra node as an ordinary RO node</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApNodeAsRoNode")]
        public bool? ApNodeAsRoNode{ get; set; }

        /// <summary>
        /// <p>Whether to forward to other nodes when a libra node fault occurs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApQueryToOtherNode")]
        public bool? ApQueryToOtherNode{ get; set; }

        /// <summary>
        /// <p>Auto load</p><p>Enumeration values:</p><ul><li>static: Static load</li><li>dynamic: Dynamic load</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalanceMode")]
        public string LoadBalanceMode{ get; set; }

        /// <summary>
        /// <p>Whether to enable full transaction split. In a transaction, split the reads before and after the transaction write to different instances for execution.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransAllSplit")]
        public bool? TransAllSplit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConsistencyType", this.ConsistencyType);
            this.SetParamSimple(map, prefix + "ConsistencyTimeOut", this.ConsistencyTimeOut);
            this.SetParamSimple(map, prefix + "WeightMode", this.WeightMode);
            this.SetParamSimple(map, prefix + "FailOver", this.FailOver);
            this.SetParamSimple(map, prefix + "AutoAddRo", this.AutoAddRo);
            this.SetParamArrayObj(map, prefix + "InstanceWeights.", this.InstanceWeights);
            this.SetParamSimple(map, prefix + "OpenRw", this.OpenRw);
            this.SetParamSimple(map, prefix + "RwType", this.RwType);
            this.SetParamSimple(map, prefix + "TransSplit", this.TransSplit);
            this.SetParamSimple(map, prefix + "AccessMode", this.AccessMode);
            this.SetParamSimple(map, prefix + "ApNodeAsRoNode", this.ApNodeAsRoNode);
            this.SetParamSimple(map, prefix + "ApQueryToOtherNode", this.ApQueryToOtherNode);
            this.SetParamSimple(map, prefix + "LoadBalanceMode", this.LoadBalanceMode);
            this.SetParamSimple(map, prefix + "TransAllSplit", this.TransAllSplit);
        }
    }
}

