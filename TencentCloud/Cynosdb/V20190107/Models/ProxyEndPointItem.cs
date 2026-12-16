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

    public class ProxyEndPointItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>vpc id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueVpcId")]
        public string UniqueVpcId{ get; set; }

        /// <summary>
        /// <p>Subnet ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueSubnetId")]
        public string UniqueSubnetId{ get; set; }

        /// <summary>
        /// <p>Security group list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// <p>Weight mode.</p><p>Valid values:</p><ul><li>system: system allocation</li><li>custom: custom</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeightMode")]
        public string WeightMode{ get; set; }

        /// <summary>
        /// <p>Whether to automatically add read-only instances.</p><p>Valid values:</p><ul><li>yes: yes</li><li>no: no</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoAddRo")]
        public string AutoAddRo{ get; set; }

        /// <summary>
        /// <p>Read/write type.</p><p>Valid values:</p><ul><li>READWRITE: read/write</li><li>READONLY: read-only</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RwType")]
        public string RwType{ get; set; }

        /// <summary>
        /// <p>Whether to enable failover.</p><p>Valid values:</p><ul><li>yes: yes</li><li>no: no</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailOver")]
        public string FailOver{ get; set; }

        /// <summary>
        /// <p>Consistency timeout period.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsistencyTimeOut")]
        public long? ConsistencyTimeOut{ get; set; }

        /// <summary>
        /// <p>Consistency type.</p><p>Valid values:</p><ul><li>eventual: eventual consistency</li><li>global: global consistency</li><li>session: session consistency</li></ul><p>This parameter can be set only when the value of RwType is READWRITE.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsistencyType")]
        public string ConsistencyType{ get; set; }

        /// <summary>
        /// <p>Whether to enable transaction splitting.</p><p>After it is enabled, reads and writes in a transaction are split to different instances for execution.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransSplit")]
        public bool? TransSplit{ get; set; }

        /// <summary>
        /// <p>Access mode.</p><p>Valid values:</p><ul><li>nearby: Nearby access</li><li>balance: Balanced allocation</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessMode")]
        public string AccessMode{ get; set; }

        /// <summary>
        /// <p>Instances and weights.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceWeights")]
        public ProxyInstanceWeight[] InstanceWeights{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Automatic load mode.</p><p>Valid values:</p><ul><li>static: Static</li><li>dynamic: Adaptive</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalanceMode")]
        public string LoadBalanceMode{ get; set; }

        /// <summary>
        /// <p>Whether to enable connection pool.</p><p>Valid values:</p><ul><li>yes: Enable</li><li>no: Disable</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenConnectionPool")]
        public string OpenConnectionPool{ get; set; }

        /// <summary>
        /// <p>Connection pool type.</p><p>Valid values:</p><ul><li>SessionConnectionPool: Session-level connection pool</li><li>TransactionConnectionPool: Transaction-level connection pool</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionPoolType")]
        public string ConnectionPoolType{ get; set; }

        /// <summary>
        /// <p>Connection pool threshold.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionPoolTimeOut")]
        public long? ConnectionPoolTimeOut{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UniqueVpcId", this.UniqueVpcId);
            this.SetParamSimple(map, prefix + "UniqueSubnetId", this.UniqueSubnetId);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamSimple(map, prefix + "WeightMode", this.WeightMode);
            this.SetParamSimple(map, prefix + "AutoAddRo", this.AutoAddRo);
            this.SetParamSimple(map, prefix + "RwType", this.RwType);
            this.SetParamSimple(map, prefix + "FailOver", this.FailOver);
            this.SetParamSimple(map, prefix + "ConsistencyTimeOut", this.ConsistencyTimeOut);
            this.SetParamSimple(map, prefix + "ConsistencyType", this.ConsistencyType);
            this.SetParamSimple(map, prefix + "TransSplit", this.TransSplit);
            this.SetParamSimple(map, prefix + "AccessMode", this.AccessMode);
            this.SetParamArrayObj(map, prefix + "InstanceWeights.", this.InstanceWeights);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "LoadBalanceMode", this.LoadBalanceMode);
            this.SetParamSimple(map, prefix + "OpenConnectionPool", this.OpenConnectionPool);
            this.SetParamSimple(map, prefix + "ConnectionPoolType", this.ConnectionPoolType);
            this.SetParamSimple(map, prefix + "ConnectionPoolTimeOut", this.ConnectionPoolTimeOut);
        }
    }
}

