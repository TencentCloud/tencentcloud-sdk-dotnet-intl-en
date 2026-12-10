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

namespace TencentCloud.Trro.V20220325.Models
{
    using System.Collections.Generic;

    public class SessionIntervalStatistic : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Number of active on-site devices.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveFieldDeviceNum")]
        public ulong? ActiveFieldDeviceNum{ get; set; }

        /// <summary>
        /// Number of active remote devices.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveRemoteDeviceNum")]
        public ulong? ActiveRemoteDeviceNum{ get; set; }

        /// <summary>
        /// Number of sessions.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionNum")]
        public ulong? SessionNum{ get; set; }

        /// <summary>
        /// Session age, unit: minutes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalDuration")]
        public ulong? TotalDuration{ get; set; }

        /// <summary>
        /// Timestamp in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public ulong? StartTime{ get; set; }

        /// <summary>
        /// Timestamp in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }

        /// <summary>
        /// Proportion of excellent sessions, unit: %.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotBadSessionRatio")]
        public ulong? NotBadSessionRatio{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ActiveFieldDeviceNum", this.ActiveFieldDeviceNum);
            this.SetParamSimple(map, prefix + "ActiveRemoteDeviceNum", this.ActiveRemoteDeviceNum);
            this.SetParamSimple(map, prefix + "SessionNum", this.SessionNum);
            this.SetParamSimple(map, prefix + "TotalDuration", this.TotalDuration);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "NotBadSessionRatio", this.NotBadSessionRatio);
        }
    }
}

