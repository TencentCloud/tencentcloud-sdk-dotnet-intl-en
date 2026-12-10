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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ResourceConfigInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Role. For example, PS, WORKER, DRIVER, and EXECUTOR.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// Number of CPU cores, which is required to be configured when resource groups are used. Unit: 1/1000, where 1000 represents 1 core.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public ulong? Cpu{ get; set; }

        /// <summary>
        /// Memory size, in MB. This parameter needs to be configured when resource groups are used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public ulong? Memory{ get; set; }

        /// <summary>
        /// GPU card type, which is required to be configured when resource groups are used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuType")]
        public string GpuType{ get; set; }

        /// <summary>
        /// Number of GPU cards, which is required to be configured when resource groups are used. Unit: 1/100, where 100 represents 1 card.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gpu")]
        public ulong? Gpu{ get; set; }

        /// <summary>
        /// CVM instance specification ID.
        /// CVM instance specification (for postpaid billing). Valid values:
        /// TI.S.LARGE.POST: 4C8G 
        /// TI.S.2XLARGE16.POST:  8C16G 
        /// TI.S.2XLARGE32.POST:  8C32G 
        /// TI.S.4XLARGE32.POST:  16C32G
        /// TI.S.4XLARGE64.POST:  16C64G
        /// TI.S.6XLARGE48.POST:  24C48G
        /// TI.S.6XLARGE96.POST:  24C96G
        /// TI.S.8XLARGE64.POST:  32C64G
        /// TI.S.8XLARGE128.POST : 32C128G
        /// TI.GN10.2XLARGE40.POST: 8C40G V100*1 
        /// TI.GN10.5XLARGE80.POST:  18C80G V100*2 
        /// TI.GN10.10XLARGE160.POST :  32C160G V100*4
        /// TI.GN10.20XLARGE320.POST :  72C320G V100*8
        /// TI.GN7.8XLARGE128.POST: 32C128G T4*1 
        /// TI.GN7.10XLARGE160.POST: 40C160G T4*2 
        /// TI.GN7.20XLARGE320.POST: 80C32
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// Number of compute nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNum")]
        public ulong? InstanceNum{ get; set; }

        /// <summary>
        /// CVM instance specification name.
        /// CVM instance specification (for postpaid billing). Valid values:
        /// 4C8G 
        /// 8C16G 
        /// 8C32G 
        /// 16C32G
        /// 6C64G
        /// 24C48G
        /// 24C96G
        /// 32C64G
        /// 32C128G
        /// 8C40G V100*1 
        /// 8C80G V100*2 
        /// 32C160G V100*4
        /// 72C320G V100*8
        /// 32C128G T4*1 
        /// 40C160G T4*2 
        /// 80C32
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypeAlias")]
        public string InstanceTypeAlias{ get; set; }

        /// <summary>
        /// RDMA configuration.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RDMAConfig")]
        public RDMAConfig RDMAConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "GpuType", this.GpuType);
            this.SetParamSimple(map, prefix + "Gpu", this.Gpu);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "InstanceNum", this.InstanceNum);
            this.SetParamSimple(map, prefix + "InstanceTypeAlias", this.InstanceTypeAlias);
            this.SetParamObj(map, prefix + "RDMAConfig.", this.RDMAConfig);
        }
    }
}

