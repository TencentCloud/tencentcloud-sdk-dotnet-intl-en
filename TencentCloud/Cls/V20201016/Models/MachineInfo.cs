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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class MachineInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Machine IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// Machine instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// Machine status. Valid values: `0`: exceptional; `1`: normal
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Machine offline time. Null indicates normal. Return a specific time in case of exceptions. Time format: YYYY-MM-DD HH:mm:ss.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineTime")]
        public string OfflineTime{ get; set; }

        /// <summary>
        /// Whether to enable automatic update for the machine. Valid values: `0`: no; `1`: yes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoUpdate")]
        public long? AutoUpdate{ get; set; }

        /// <summary>
        /// Current machine version number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// Machine upgrade status. 0: Upgrade successful; 1: Upgrading; -1: Upgrade failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateStatus")]
        public long? UpdateStatus{ get; set; }

        /// <summary>
        /// Machine upgrade result identifier.0: Success; 1200: Upgrade successful; Other values indicate exceptions.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrCode")]
        public long? ErrCode{ get; set; }

        /// <summary>
        /// Machine upgrade result information."ok": Success; "update success": Upgrade successful; Other values indicate the reason for failure.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrMsg")]
        public string ErrMsg{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "OfflineTime", this.OfflineTime);
            this.SetParamSimple(map, prefix + "AutoUpdate", this.AutoUpdate);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "UpdateStatus", this.UpdateStatus);
            this.SetParamSimple(map, prefix + "ErrCode", this.ErrCode);
            this.SetParamSimple(map, prefix + "ErrMsg", this.ErrMsg);
        }
    }
}

