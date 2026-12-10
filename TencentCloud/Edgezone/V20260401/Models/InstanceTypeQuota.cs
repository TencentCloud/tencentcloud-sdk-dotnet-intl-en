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

namespace TencentCloud.Edgezone.V20260401.Models
{
    using System.Collections.Generic;

    public class InstanceTypeQuota : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Availability zone code.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Model specifications.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// Model family.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceFamily")]
        public string InstanceFamily{ get; set; }

        /// <summary>
        /// Model family name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceFamilyName")]
        public string InstanceFamilyName{ get; set; }

        /// <summary>
        /// Number of CPU cores.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuCores")]
        public long? CpuCores{ get; set; }

        /// <summary>
        /// CPU type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuType")]
        public string CpuType{ get; set; }

        /// <summary>
        /// Memory size (GB).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryGb")]
        public long? MemoryGb{ get; set; }

        /// <summary>
        /// System disk type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDiskType")]
        public string SystemDiskType{ get; set; }

        /// <summary>
        /// System disk size (GB).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDiskSize")]
        public long? SystemDiskSize{ get; set; }

        /// <summary>
        /// Number of system disks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDiskCount")]
        public ulong? SystemDiskCount{ get; set; }

        /// <summary>
        /// Data disk type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDiskType")]
        public string DataDiskType{ get; set; }

        /// <summary>
        /// Data disk size (GB).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDiskSize")]
        public long? DataDiskSize{ get; set; }

        /// <summary>
        /// Number of data disks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDiskCount")]
        public ulong? DataDiskCount{ get; set; }

        /// <summary>
        /// Second set of data disk types
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryDataDiskType")]
        public string SecondaryDataDiskType{ get; set; }

        /// <summary>
        /// Data disk size of the second group (GB)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryDataDiskSize")]
        public long? SecondaryDataDiskSize{ get; set; }

        /// <summary>
        /// Number of data disks in the second set
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryDataDiskCount")]
        public long? SecondaryDataDiskCount{ get; set; }

        /// <summary>
        /// Disk description string (backward compatibility).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// Network interface type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInterfaceType")]
        public string NetworkInterfaceType{ get; set; }

        /// <summary>
        /// GPU type. Empty string if no GPU is available.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuType")]
        public string GpuType{ get; set; }

        /// <summary>
        /// Quota quantity
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quota")]
        public ulong? Quota{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "InstanceFamily", this.InstanceFamily);
            this.SetParamSimple(map, prefix + "InstanceFamilyName", this.InstanceFamilyName);
            this.SetParamSimple(map, prefix + "CpuCores", this.CpuCores);
            this.SetParamSimple(map, prefix + "CpuType", this.CpuType);
            this.SetParamSimple(map, prefix + "MemoryGb", this.MemoryGb);
            this.SetParamSimple(map, prefix + "SystemDiskType", this.SystemDiskType);
            this.SetParamSimple(map, prefix + "SystemDiskSize", this.SystemDiskSize);
            this.SetParamSimple(map, prefix + "SystemDiskCount", this.SystemDiskCount);
            this.SetParamSimple(map, prefix + "DataDiskType", this.DataDiskType);
            this.SetParamSimple(map, prefix + "DataDiskSize", this.DataDiskSize);
            this.SetParamSimple(map, prefix + "DataDiskCount", this.DataDiskCount);
            this.SetParamSimple(map, prefix + "SecondaryDataDiskType", this.SecondaryDataDiskType);
            this.SetParamSimple(map, prefix + "SecondaryDataDiskSize", this.SecondaryDataDiskSize);
            this.SetParamSimple(map, prefix + "SecondaryDataDiskCount", this.SecondaryDataDiskCount);
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "NetworkInterfaceType", this.NetworkInterfaceType);
            this.SetParamSimple(map, prefix + "GpuType", this.GpuType);
            this.SetParamSimple(map, prefix + "Quota", this.Quota);
        }
    }
}

