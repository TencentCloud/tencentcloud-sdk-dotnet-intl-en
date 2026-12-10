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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class ImageRepoRegistryInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Repository ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryId")]
        public ulong? RegistryId{ get; set; }

        /// <summary>
        /// Repository Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Repository type, list: harbor, tcr
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryType")]
        public string RegistryType{ get; set; }

        /// <summary>
        /// Warehouse url
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Network type, list: public
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetType")]
        public string NetType{ get; set; }

        /// <summary>
        /// Region, list: default
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryRegion")]
        public string RegistryRegion{ get; set; }

        /// <summary>
        /// warehouse version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryVersion")]
        public string RegistryVersion{ get; set; }

        /// <summary>
        /// Repository connection error message (to be deprecated). Use ConnDetectException.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectMsg")]
        public string ConnectMsg{ get; set; }

        /// <summary>
        /// Connectivity Check Method
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnDetectType")]
        public string ConnDetectType{ get; set; }

        /// <summary>
        /// Connectivity Check Host Count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnDetectHostCount")]
        public ulong? ConnDetectHostCount{ get; set; }

        /// <summary>
        /// Connectivity Check Details
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnDetectDetail")]
        public RegistryConnDetectResult[] ConnDetectDetail{ get; set; }

        /// <summary>
        /// Instance ID in TCR Scenario
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// Most Recent Time for Successful Synchronization
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestSyncTime")]
        public string LatestSyncTime{ get; set; }

        /// <summary>
        /// Synchronization status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStatus")]
        public string SyncStatus{ get; set; }

        /// <summary>
        /// Synchronization Failure Reason
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncFailReason")]
        public string SyncFailReason{ get; set; }

        /// <summary>
        /// Synchronization Failure Solution
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncSolution")]
        public string SyncSolution{ get; set; }

        /// <summary>
        /// Synchronization Failure Information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMessage")]
        public string SyncMessage{ get; set; }

        /// <summary>
        /// Synchronization method. 0: full synchronization; 1: incremental synchronization.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public ulong? SyncMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RegistryId", this.RegistryId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "RegistryType", this.RegistryType);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "NetType", this.NetType);
            this.SetParamSimple(map, prefix + "RegistryRegion", this.RegistryRegion);
            this.SetParamSimple(map, prefix + "RegistryVersion", this.RegistryVersion);
            this.SetParamSimple(map, prefix + "ConnectMsg", this.ConnectMsg);
            this.SetParamSimple(map, prefix + "ConnDetectType", this.ConnDetectType);
            this.SetParamSimple(map, prefix + "ConnDetectHostCount", this.ConnDetectHostCount);
            this.SetParamArrayObj(map, prefix + "ConnDetectDetail.", this.ConnDetectDetail);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "LatestSyncTime", this.LatestSyncTime);
            this.SetParamSimple(map, prefix + "SyncStatus", this.SyncStatus);
            this.SetParamSimple(map, prefix + "SyncFailReason", this.SyncFailReason);
            this.SetParamSimple(map, prefix + "SyncSolution", this.SyncSolution);
            this.SetParamSimple(map, prefix + "SyncMessage", this.SyncMessage);
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
        }
    }
}

