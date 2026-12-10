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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class Disk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Data disk type, which is available when an EMR container cluster is created. Valid values:
        /// <li>CLOUD_SSD: SSD Cloud Disk</li>
        /// <li>CLOUD_PREMIUM: Premium Disk</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// Single block size (GB).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskCapacity")]
        public long? DiskCapacity{ get; set; }

        /// <summary>
        /// Number of data disks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskNumber")]
        public long? DiskNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "DiskCapacity", this.DiskCapacity);
            this.SetParamSimple(map, prefix + "DiskNumber", this.DiskNumber);
        }
    }
}

