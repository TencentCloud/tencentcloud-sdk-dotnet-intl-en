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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class MachineProcess : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Process description</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// <p>First collection time (Unix timestamp).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTime")]
        public long? FirstTime{ get; set; }

        /// <summary>
        /// <p>Associated group</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>Digital signature. Parameter value: 0 - none, 1 - present</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasSign")]
        public long? HasSign{ get; set; }

        /// <summary>
        /// <p>Whether to install via a package. Valid values: 0 (no) and 1 (yes).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstallByPackage")]
        public long? InstallByPackage{ get; set; }

        /// <summary>
        /// <p>Whether to add</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNew")]
        public long? IsNew{ get; set; }

        /// <summary>
        /// <p>Host basic information</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineInfo")]
        public MachineBaseInfo MachineInfo{ get; set; }

        /// <summary>
        /// <p>Process MD5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Md5")]
        public string Md5{ get; set; }

        /// <summary>
        /// <p>Name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Software package name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageName")]
        public string PackageName{ get; set; }

        /// <summary>
        /// <p>Startup parameter</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Param")]
        public string Param{ get; set; }

        /// <summary>
        /// <p>Parent process name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentProcessName")]
        public string ParentProcessName{ get; set; }

        /// <summary>
        /// <p>Path.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>Process ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pid")]
        public string Pid{ get; set; }

        /// <summary>
        /// <p>Parent process PID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ppid")]
        public string Ppid{ get; set; }

        /// <summary>
        /// <p>Startup time (Unix timestamp).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// <p>TTY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tty")]
        public string Tty{ get; set; }

        /// <summary>
        /// <p>Process status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Data update time (Unix timestamp)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }

        /// <summary>
        /// <p>User</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// <p>Version.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "HasSign", this.HasSign);
            this.SetParamSimple(map, prefix + "InstallByPackage", this.InstallByPackage);
            this.SetParamSimple(map, prefix + "IsNew", this.IsNew);
            this.SetParamObj(map, prefix + "MachineInfo.", this.MachineInfo);
            this.SetParamSimple(map, prefix + "Md5", this.Md5);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PackageName", this.PackageName);
            this.SetParamSimple(map, prefix + "Param", this.Param);
            this.SetParamSimple(map, prefix + "ParentProcessName", this.ParentProcessName);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "Pid", this.Pid);
            this.SetParamSimple(map, prefix + "Ppid", this.Ppid);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "Tty", this.Tty);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "Version", this.Version);
        }
    }
}

