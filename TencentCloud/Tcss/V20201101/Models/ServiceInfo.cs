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

    public class ServiceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Service ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceID")]
        public string ServiceID{ get; set; }

        /// <summary>
        /// Server ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostID")]
        public string HostID{ get; set; }

        /// <summary>
        /// Server IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostIP")]
        public string HostIP{ get; set; }

        /// <summary>
        /// Container name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerName")]
        public string ContainerName{ get; set; }

        /// <summary>
        /// Service name, such as `nginx` and `redis`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// Account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunAs")]
        public string RunAs{ get; set; }

        /// <summary>
        /// Listened port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Listen")]
        public string[] Listen{ get; set; }

        /// <summary>
        /// Configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public string Config{ get; set; }

        /// <summary>
        /// Number of associated processes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessCnt")]
        public ulong? ProcessCnt{ get; set; }

        /// <summary>
        /// Access log
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessLog")]
        public string AccessLog{ get; set; }

        /// <summary>
        /// Error log
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorLog")]
        public string ErrorLog{ get; set; }

        /// <summary>
        /// Data directory
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataPath")]
        public string DataPath{ get; set; }

        /// <summary>
        /// Web directory
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebRoot")]
        public string WebRoot{ get; set; }

        /// <summary>
        /// ID of the associated process
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pids")]
        public ulong?[] Pids{ get; set; }

        /// <summary>
        /// Service type. Valid values: `app`, `web`, `db`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainType")]
        public string MainType{ get; set; }

        /// <summary>
        /// Execution file
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Exe")]
        public string Exe{ get; set; }

        /// <summary>
        /// Service command line parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameter")]
        public string Parameter{ get; set; }

        /// <summary>
        /// Container ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerId")]
        public string ContainerId{ get; set; }

        /// <summary>
        /// Server name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// Public IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// Node ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeID")]
        public string NodeID{ get; set; }

        /// <summary>
        /// Pod IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodIP")]
        public string PodIP{ get; set; }

        /// <summary>
        /// Pod name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodName")]
        public string PodName{ get; set; }

        /// <summary>
        /// Node type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }

        /// <summary>
        /// UID of the super node
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeUniqueID")]
        public string NodeUniqueID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceID", this.ServiceID);
            this.SetParamSimple(map, prefix + "HostID", this.HostID);
            this.SetParamSimple(map, prefix + "HostIP", this.HostIP);
            this.SetParamSimple(map, prefix + "ContainerName", this.ContainerName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "RunAs", this.RunAs);
            this.SetParamArraySimple(map, prefix + "Listen.", this.Listen);
            this.SetParamSimple(map, prefix + "Config", this.Config);
            this.SetParamSimple(map, prefix + "ProcessCnt", this.ProcessCnt);
            this.SetParamSimple(map, prefix + "AccessLog", this.AccessLog);
            this.SetParamSimple(map, prefix + "ErrorLog", this.ErrorLog);
            this.SetParamSimple(map, prefix + "DataPath", this.DataPath);
            this.SetParamSimple(map, prefix + "WebRoot", this.WebRoot);
            this.SetParamArraySimple(map, prefix + "Pids.", this.Pids);
            this.SetParamSimple(map, prefix + "MainType", this.MainType);
            this.SetParamSimple(map, prefix + "Exe", this.Exe);
            this.SetParamSimple(map, prefix + "Parameter", this.Parameter);
            this.SetParamSimple(map, prefix + "ContainerId", this.ContainerId);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "NodeID", this.NodeID);
            this.SetParamSimple(map, prefix + "PodIP", this.PodIP);
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamSimple(map, prefix + "NodeUniqueID", this.NodeUniqueID);
        }
    }
}

