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

    public class AssetCoreModuleBaseInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// Path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// Version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// Server IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineIp")]
        public string MachineIp{ get; set; }

        /// <summary>
        /// Server name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineName")]
        public string MachineName{ get; set; }

        /// <summary>
        /// Operating system
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsInfo")]
        public string OsInfo{ get; set; }

        /// <summary>
        /// Module size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public ulong? Size{ get; set; }

        /// <summary>
        /// Number of dependent processes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessCount")]
        public ulong? ProcessCount{ get; set; }

        /// <summary>
        /// Number of dependent modules
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleCount")]
        public ulong? ModuleCount{ get; set; }

        /// <summary>
        /// Module ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Host QUUID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// Host UUID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// Data update time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// First collection time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTime")]
        public string FirstTime{ get; set; }

        /// <summary>
        /// Whether new [0: no|1: yes]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNew")]
        public long? IsNew{ get; set; }

        /// <summary>
        /// Server Public IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineWanIp")]
        public string MachineWanIp{ get; set; }

        /// <summary>
        ///  Additional information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineExtraInfo")]
        public MachineExtraInfo MachineExtraInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "MachineIp", this.MachineIp);
            this.SetParamSimple(map, prefix + "MachineName", this.MachineName);
            this.SetParamSimple(map, prefix + "OsInfo", this.OsInfo);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "ProcessCount", this.ProcessCount);
            this.SetParamSimple(map, prefix + "ModuleCount", this.ModuleCount);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
            this.SetParamSimple(map, prefix + "IsNew", this.IsNew);
            this.SetParamSimple(map, prefix + "MachineWanIp", this.MachineWanIp);
            this.SetParamObj(map, prefix + "MachineExtraInfo.", this.MachineExtraInfo);
        }
    }
}

