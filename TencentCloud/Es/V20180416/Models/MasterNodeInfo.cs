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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class MasterNodeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Whether the dedicated master node is enabled or not
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableDedicatedMaster")]
        public bool? EnableDedicatedMaster{ get; set; }

        /// <summary>
        /// Dedicated primary node specification<li>ES.S1.SMALL2: 1-core 2G</li><li>ES.S1.MEDIUM4: 2-core 4G</li><li>ES.S1.MEDIUM8: 2-core 8G</li><li>ES.S1.LARGE16: 4-core 16G</li><li>ES.S1.2XLARGE32: 8-core 32G</li><li>ES.S1.4XLARGE32: 16-core 32G</li><li>ES.S1.4XLARGE64: 16-core 64G</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNodeType")]
        public string MasterNodeType{ get; set; }

        /// <summary>
        /// Number of dedicated primary nodes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNodeNum")]
        public ulong? MasterNodeNum{ get; set; }

        /// <summary>
        /// Number of CPU cores of the dedicated master node
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNodeCpuNum")]
        public ulong? MasterNodeCpuNum{ get; set; }

        /// <summary>
        /// Dedicated primary node memory size, in GB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNodeMemSize")]
        public ulong? MasterNodeMemSize{ get; set; }

        /// <summary>
        /// Dedicated primary node disk size in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNodeDiskSize")]
        public ulong? MasterNodeDiskSize{ get; set; }

        /// <summary>
        /// Dedicated primary node disk type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNodeDiskType")]
        public string MasterNodeDiskType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnableDedicatedMaster", this.EnableDedicatedMaster);
            this.SetParamSimple(map, prefix + "MasterNodeType", this.MasterNodeType);
            this.SetParamSimple(map, prefix + "MasterNodeNum", this.MasterNodeNum);
            this.SetParamSimple(map, prefix + "MasterNodeCpuNum", this.MasterNodeCpuNum);
            this.SetParamSimple(map, prefix + "MasterNodeMemSize", this.MasterNodeMemSize);
            this.SetParamSimple(map, prefix + "MasterNodeDiskSize", this.MasterNodeDiskSize);
            this.SetParamSimple(map, prefix + "MasterNodeDiskType", this.MasterNodeDiskType);
        }
    }
}

