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

    public class ContainerInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Container ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerID")]
        public string ContainerID{ get; set; }

        /// <summary>
        /// Container name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerName")]
        public string ContainerName{ get; set; }

        /// <summary>
        /// Container status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Operator
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunAs")]
        public string RunAs{ get; set; }

        /// <summary>
        /// Command line
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cmd")]
        public string Cmd{ get; set; }

        /// <summary>
        /// CPU utilization * 1000
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CPUUsage")]
        public ulong? CPUUsage{ get; set; }

        /// <summary>
        /// Memory usage in KB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RamUsage")]
        public ulong? RamUsage{ get; set; }

        /// <summary>
        /// Image name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// Image ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageID")]
        public string ImageID{ get; set; }

        /// <summary>
        /// Image ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("POD")]
        public string POD{ get; set; }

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
        /// Update time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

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
        /// Network status
        /// `NORMAL`: 	Not isolated.
        /// `ISOLATED`: 		Isolated.
        /// `ISOLATING`: 		Isolating.
        /// `ISOLATE_FAILED`: 	Isolation failed.
        /// `RESTORING`: Recovering.
        /// `RESTORE_FAILED`: Recovery failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetStatus")]
        public string NetStatus{ get; set; }

        /// <summary>
        /// Sub-status of the network
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetSubStatus")]
        public string NetSubStatus{ get; set; }

        /// <summary>
        /// Isolate source
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateSource")]
        public string IsolateSource{ get; set; }

        /// <summary>
        /// Isolation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateTime")]
        public string IsolateTime{ get; set; }

        /// <summary>
        /// Super node ID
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
        /// Node type. Valid values: `NORMAL` (general node), `SUPER` (super node)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }

        /// <summary>
        /// UID of the super node
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeUniqueID")]
        public string NodeUniqueID{ get; set; }

        /// <summary>
        /// Number of CPU cores used by the pod
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodCpu")]
        public long? PodCpu{ get; set; }

        /// <summary>
        /// Memory specification of the Pod
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodMem")]
        public long? PodMem{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterID")]
        public string ClusterID{ get; set; }

        /// <summary>
        /// pod uid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodUid")]
        public string PodUid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ContainerID", this.ContainerID);
            this.SetParamSimple(map, prefix + "ContainerName", this.ContainerName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "RunAs", this.RunAs);
            this.SetParamSimple(map, prefix + "Cmd", this.Cmd);
            this.SetParamSimple(map, prefix + "CPUUsage", this.CPUUsage);
            this.SetParamSimple(map, prefix + "RamUsage", this.RamUsage);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "ImageID", this.ImageID);
            this.SetParamSimple(map, prefix + "POD", this.POD);
            this.SetParamSimple(map, prefix + "HostID", this.HostID);
            this.SetParamSimple(map, prefix + "HostIP", this.HostIP);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "NetStatus", this.NetStatus);
            this.SetParamSimple(map, prefix + "NetSubStatus", this.NetSubStatus);
            this.SetParamSimple(map, prefix + "IsolateSource", this.IsolateSource);
            this.SetParamSimple(map, prefix + "IsolateTime", this.IsolateTime);
            this.SetParamSimple(map, prefix + "NodeID", this.NodeID);
            this.SetParamSimple(map, prefix + "PodIP", this.PodIP);
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamSimple(map, prefix + "NodeUniqueID", this.NodeUniqueID);
            this.SetParamSimple(map, prefix + "PodCpu", this.PodCpu);
            this.SetParamSimple(map, prefix + "PodMem", this.PodMem);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "ClusterID", this.ClusterID);
            this.SetParamSimple(map, prefix + "PodUid", this.PodUid);
        }
    }
}

