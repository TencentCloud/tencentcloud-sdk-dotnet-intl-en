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

    public class ModifyProxyRwSplitRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Cluster ID, for example, cynosdbmysql-asd123</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>Database Proxy Group ID, for example, cynosdbmysql-proxy-qwe123</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyGroupId")]
        public string ProxyGroupId{ get; set; }

        /// <summary>
        /// <p>Consistency type; "eventual"-final consistency, "session"-session consistency, "global"-global consistency</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsistencyType")]
        public string ConsistencyType{ get; set; }

        /// <summary>
        /// <p>Consistency timeout. Value range: 0–1000000 (ms). If set to 0, requests will wait indefinitely when a read-only instance has a delay that causes the consistency policy to fail.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsistencyTimeOut")]
        public string ConsistencyTimeOut{ get; set; }

        /// <summary>
        /// <p>Read-write weight allocation mode; system auto-assignment: "system", custom: "custom"</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeightMode")]
        public string WeightMode{ get; set; }

        /// <summary>
        /// <p>Instance Read-Only Weight.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceWeights")]
        public ProxyInstanceWeight[] InstanceWeights{ get; set; }

        /// <summary>
        /// <p>Whether failover is enabled. After a fault occurs on the proxy, the connection address will be routed to the primary instance. Value: "yes", "no"</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailOver")]
        public string FailOver{ get; set; }

        /// <summary>
        /// <p>Whether to automatically add read-only instance. Parameter Value: "yes", "no"</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoAddRo")]
        public string AutoAddRo{ get; set; }

        /// <summary>
        /// <p>Whether to enable read-write separation.<br>This parameter is deprecated. Set the read-write attribute through RwType.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenRw")]
        public string OpenRw{ get; set; }

        /// <summary>
        /// <p>Read-write type:<br>READWRITE,READONLY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RwType")]
        public string RwType{ get; set; }

        /// <summary>
        /// <p>Transaction split.<br>Split reads and writes in a transaction to different instances for execution.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransSplit")]
        public bool? TransSplit{ get; set; }

        /// <summary>
        /// <p>Connection mode: <br>nearby, balance</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessMode")]
        public string AccessMode{ get; set; }

        /// <summary>
        /// <p>Whether to enable connection pool: <br>yes,no</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenConnectionPool")]
        public string OpenConnectionPool{ get; set; }

        /// <summary>
        /// <p>Connection pool type: <br>SessionConnectionPool</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionPoolType")]
        public string ConnectionPoolType{ get; set; }

        /// <summary>
        /// <p>Connection pool time.<br>Optional range: 0–300 (seconds)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionPoolTimeOut")]
        public long? ConnectionPoolTimeOut{ get; set; }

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
        /// <p>Load balancing mode</p><p>Enumeration values:</p><ul><li>static: Static load</li><li>dynamic: Dynamic load</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalanceMode")]
        public string LoadBalanceMode{ get; set; }

        /// <summary>
        /// <p>Whether to enable full transactional split. In a transaction, split the reads before and after the write to different instances for execution.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransAllSplit")]
        public bool? TransAllSplit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ProxyGroupId", this.ProxyGroupId);
            this.SetParamSimple(map, prefix + "ConsistencyType", this.ConsistencyType);
            this.SetParamSimple(map, prefix + "ConsistencyTimeOut", this.ConsistencyTimeOut);
            this.SetParamSimple(map, prefix + "WeightMode", this.WeightMode);
            this.SetParamArrayObj(map, prefix + "InstanceWeights.", this.InstanceWeights);
            this.SetParamSimple(map, prefix + "FailOver", this.FailOver);
            this.SetParamSimple(map, prefix + "AutoAddRo", this.AutoAddRo);
            this.SetParamSimple(map, prefix + "OpenRw", this.OpenRw);
            this.SetParamSimple(map, prefix + "RwType", this.RwType);
            this.SetParamSimple(map, prefix + "TransSplit", this.TransSplit);
            this.SetParamSimple(map, prefix + "AccessMode", this.AccessMode);
            this.SetParamSimple(map, prefix + "OpenConnectionPool", this.OpenConnectionPool);
            this.SetParamSimple(map, prefix + "ConnectionPoolType", this.ConnectionPoolType);
            this.SetParamSimple(map, prefix + "ConnectionPoolTimeOut", this.ConnectionPoolTimeOut);
            this.SetParamSimple(map, prefix + "ApNodeAsRoNode", this.ApNodeAsRoNode);
            this.SetParamSimple(map, prefix + "ApQueryToOtherNode", this.ApQueryToOtherNode);
            this.SetParamSimple(map, prefix + "LoadBalanceMode", this.LoadBalanceMode);
            this.SetParamSimple(map, prefix + "TransAllSplit", this.TransAllSplit);
        }
    }
}

