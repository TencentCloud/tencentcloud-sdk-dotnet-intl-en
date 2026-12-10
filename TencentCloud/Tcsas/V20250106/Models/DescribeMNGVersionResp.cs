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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class DescribeMNGVersionResp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Mini game appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// <p>Task ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>Task status. Valid values: 1: Pending; 20: Running; 30: Failed; 60: Succeeded.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public long? TaskStatus{ get; set; }

        /// <summary>
        /// <p>Task status information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskMsg")]
        public string TaskMsg{ get; set; }

        /// <summary>
        /// <p>Mini game version ID (returned upon successful compilation).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersionId")]
        public long? MNPVersionId{ get; set; }

        /// <summary>
        /// <p>QR code expiration time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public long? ExpireTime{ get; set; }

        /// <summary>
        /// <p>Version QR code.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QRCode")]
        public string QRCode{ get; set; }

        /// <summary>
        /// <p>Compilation package information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubPackageInfos")]
        public MNPVersionSubPackageInfo[] SubPackageInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
            this.SetParamSimple(map, prefix + "TaskMsg", this.TaskMsg);
            this.SetParamSimple(map, prefix + "MNPVersionId", this.MNPVersionId);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "QRCode", this.QRCode);
            this.SetParamArrayObj(map, prefix + "SubPackageInfos.", this.SubPackageInfos);
        }
    }
}

