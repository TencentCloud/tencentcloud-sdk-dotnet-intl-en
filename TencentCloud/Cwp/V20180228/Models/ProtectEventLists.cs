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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class ProtectEventLists : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Server name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// Server IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostIp")]
        public string HostIp{ get; set; }

        /// <summary>
        /// Event address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventDir")]
        public string EventDir{ get; set; }

        /// <summary>
        /// Event type. 0: Content Modification Recovery; 1: Permission Modification Recovery; 2: Ownership Modification Recovery; 3: Deletion Recovery; 4: Newly-added Deletion
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public ulong? EventType{ get; set; }

        /// <summary>
        /// Event status. 1: restored. 0: unrecovered
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventStatus")]
        public ulong? EventStatus{ get; set; }

        /// <summary>
        /// Detection time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Recovery time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreTime")]
        public string RestoreTime{ get; set; }

        /// <summary>
        /// Unique ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// File type. 0: normal file; 1: directory; 2: soft link
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public ulong? FileType{ get; set; }

        /// <summary>
        /// Host Additional Information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineExtraInfo")]
        public MachineExtraInfo MachineExtraInfo{ get; set; }

        /// <summary>
        /// Machine instance UUID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "HostIp", this.HostIp);
            this.SetParamSimple(map, prefix + "EventDir", this.EventDir);
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
            this.SetParamSimple(map, prefix + "EventStatus", this.EventStatus);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "RestoreTime", this.RestoreTime);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamObj(map, prefix + "MachineExtraInfo.", this.MachineExtraInfo);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
        }
    }
}

