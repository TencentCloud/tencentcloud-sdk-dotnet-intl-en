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

    public class VulDefenceEventDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Vulnerability name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulName")]
        public string VulName{ get; set; }

        /// <summary>
        /// CVE ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CveId")]
        public string CveId{ get; set; }

        /// <summary>
        /// Vulnerability Event ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// Host QUUID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// Host name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// Private IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// Public IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// 0: Attack Attempt (WeDetect); 1: Successful Attack Attempt (WeDetect); 2: RASP Defense Event
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public ulong? EventType{ get; set; }

        /// <summary>
        /// Attack source IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIp")]
        public string SourceIp{ get; set; }

        /// <summary>
        /// City of the attack source IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public string City{ get; set; }

        /// <summary>
        /// Attack source port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourcePort")]
        public ulong?[] SourcePort{ get; set; }

        /// <summary>
        /// Event Creation Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Update Event Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MergeTime")]
        public string MergeTime{ get; set; }

        /// <summary>
        /// Number of Occurrences
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public long? Count{ get; set; }

        /// <summary>
        /// Status. 0: Pending; 1: Defended; 2: Processed; 3: Ignored; 4: Deleted
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// ONLINE OFFLINE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineStatus")]
        public string MachineStatus{ get; set; }

        /// <summary>
        /// Vulnerability Description Information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Fixing suggestion
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fix")]
        public string Fix{ get; set; }

        /// <summary>
        /// Attack Payload
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkPayload")]
        public string NetworkPayload{ get; set; }

        /// <summary>
        /// Associated Process PID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pid")]
        public long? Pid{ get; set; }

        /// <summary>
        /// Associated Process Main Class Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainClass")]
        public string MainClass{ get; set; }

        /// <summary>
        /// Stack Information (Unique for RASP)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StackTrace")]
        public string StackTrace{ get; set; }

        /// <summary>
        /// Vulnerability ID-Related Event Details (JSON array format, unique to RASP)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventDetail")]
        public string EventDetail{ get; set; }

        /// <summary>
        /// Host Compromise Event Process Tree (JSON format, unique to WeDetect)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceptionPstree")]
        public string ExceptionPstree{ get; set; }

        /// <summary>
        /// Host Additional Information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineExtraInfo")]
        public MachineExtraInfo MachineExtraInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VulName", this.VulName);
            this.SetParamSimple(map, prefix + "CveId", this.CveId);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
            this.SetParamSimple(map, prefix + "SourceIp", this.SourceIp);
            this.SetParamSimple(map, prefix + "City", this.City);
            this.SetParamArraySimple(map, prefix + "SourcePort.", this.SourcePort);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "MergeTime", this.MergeTime);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "MachineStatus", this.MachineStatus);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Fix", this.Fix);
            this.SetParamSimple(map, prefix + "NetworkPayload", this.NetworkPayload);
            this.SetParamSimple(map, prefix + "Pid", this.Pid);
            this.SetParamSimple(map, prefix + "MainClass", this.MainClass);
            this.SetParamSimple(map, prefix + "StackTrace", this.StackTrace);
            this.SetParamSimple(map, prefix + "EventDetail", this.EventDetail);
            this.SetParamSimple(map, prefix + "ExceptionPstree", this.ExceptionPstree);
            this.SetParamObj(map, prefix + "MachineExtraInfo.", this.MachineExtraInfo);
        }
    }
}

