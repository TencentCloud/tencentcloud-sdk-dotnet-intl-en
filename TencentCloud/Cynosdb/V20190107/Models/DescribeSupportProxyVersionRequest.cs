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

    public class DescribeSupportProxyVersionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Cluster ID. Either this parameter or Zone/DbVersion/CynosVersion is required: It is required when querying proxy versions supported by existing clusters; If not passed, it indicates a pre-creation query scenario, in which case Zone, DbVersion, and CynosVersion must be passed at the same time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>Database proxy group ID. It is valid only when ClusterId is passed. If passed, the current proxy version is returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyGroupId")]
        public string ProxyGroupId{ get; set; }

        /// <summary>
        /// <p>AZ, such as ap-guangzhou-3. It is required in the pre-creation query scenario (when ClusterId is not passed).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>Database engine version, such as 5.7 and 8.0. It is required in the pre-creation query scenario (when ClusterId is not passed).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbVersion")]
        public string DbVersion{ get; set; }

        /// <summary>
        /// <p>Target kernel version, such as 3.1.20.001. It is required in the pre-creation query scenario (when ClusterId is not passed).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CynosVersion")]
        public string CynosVersion{ get; set; }

        /// <summary>
        /// <p>Storage version. Valid values: 1.0 and 2.0. This parameter is optional and valid only in the pre-creation query scenario.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageVersion")]
        public string StorageVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ProxyGroupId", this.ProxyGroupId);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "DbVersion", this.DbVersion);
            this.SetParamSimple(map, prefix + "CynosVersion", this.CynosVersion);
            this.SetParamSimple(map, prefix + "StorageVersion", this.StorageVersion);
        }
    }
}

