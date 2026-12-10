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

    public class MultiDisk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cloud disk type. Valid values:
        /// <li>CLOUD_SSD: Cloud SSD</li>
        /// <li>CLOUD_PREMIUM: Premium Disk</li>
        /// <li>CLOUD_HSSD: Enhanced SSD</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// Cloud disk size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Volume")]
        public long? Volume{ get; set; }

        /// <summary>
        /// Number of cloud disks of this type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public long? Count{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "Volume", this.Volume);
            this.SetParamSimple(map, prefix + "Count", this.Count);
        }
    }
}

