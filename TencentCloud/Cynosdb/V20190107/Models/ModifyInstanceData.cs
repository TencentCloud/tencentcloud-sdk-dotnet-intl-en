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

    public class ModifyInstanceData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// CPU after configuration change
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// Memory after configuration change
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// Storage limit after configuration change
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageLimit")]
        public long? StorageLimit{ get; set; }

        /// <summary>
        /// CPU before specification adjustment
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldCpu")]
        public long? OldCpu{ get; set; }

        /// <summary>
        /// Memory before specification modification
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldMemory")]
        public long? OldMemory{ get; set; }

        /// <summary>
        /// Storage limit before configuration change
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldStorageLimit")]
        public long? OldStorageLimit{ get; set; }

        /// <summary>
        /// Instance machine type before scaling
        /// 1. common: universal type.
        /// 2. exclusive: dedicated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldDeviceType")]
        public string OldDeviceType{ get; set; }

        /// <summary>
        /// Instance machine type after scaling
        /// 1. common: universal type.
        /// 2. exclusive: dedicated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// Upgrade method. Switch after the upgrade is completed or switch during the maintenance window.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeType")]
        public string UpgradeType{ get; set; }

        /// <summary>
        /// Number of libra nodes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LibraNodeCount")]
        public long? LibraNodeCount{ get; set; }

        /// <summary>
        /// Original libra node count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldLibraNodeCount")]
        public long? OldLibraNodeCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "StorageLimit", this.StorageLimit);
            this.SetParamSimple(map, prefix + "OldCpu", this.OldCpu);
            this.SetParamSimple(map, prefix + "OldMemory", this.OldMemory);
            this.SetParamSimple(map, prefix + "OldStorageLimit", this.OldStorageLimit);
            this.SetParamSimple(map, prefix + "OldDeviceType", this.OldDeviceType);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "UpgradeType", this.UpgradeType);
            this.SetParamSimple(map, prefix + "LibraNodeCount", this.LibraNodeCount);
            this.SetParamSimple(map, prefix + "OldLibraNodeCount", this.OldLibraNodeCount);
        }
    }
}

