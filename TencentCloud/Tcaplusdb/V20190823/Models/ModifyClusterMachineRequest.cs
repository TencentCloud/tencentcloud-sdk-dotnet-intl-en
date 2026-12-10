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

namespace TencentCloud.Tcaplusdb.V20190823.Models
{
    using System.Collections.Generic;

    public class ModifyClusterMachineRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Information of the machines at the storage layer (tcapsvr)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerList")]
        public MachineInfo[] ServerList{ get; set; }

        /// <summary>
        /// Information of the machines at the access layer (tcaproxy)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyList")]
        public MachineInfo[] ProxyList{ get; set; }

        /// <summary>
        /// Cluster type. Valid values: `1` (standard), `2` (dedicated)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public long? ClusterType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamArrayObj(map, prefix + "ServerList.", this.ServerList);
            this.SetParamArrayObj(map, prefix + "ProxyList.", this.ProxyList);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
        }
    }
}

