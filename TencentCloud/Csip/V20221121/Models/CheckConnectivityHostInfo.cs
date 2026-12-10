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

    public class CheckConnectivityHostInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Host ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostId")]
        public string HostId{ get; set; }

        /// <summary>
        /// <p>Host ip address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostIp")]
        public string HostIp{ get; set; }

        /// <summary>
        /// <p>host name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// <p>docker version</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DockerVersion")]
        public string DockerVersion{ get; set; }

        /// <summary>
        /// <p>docker file system type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DockerFileSystemDriver")]
        public string DockerFileSystemDriver{ get; set; }

        /// <summary>
        /// <p>Status.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Whether it is a container.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsContainerd")]
        public bool? IsContainerd{ get; set; }

        /// <summary>
        /// <p>Specific host types.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineType")]
        public string MachineType{ get; set; }

        /// <summary>
        /// <p>Public ip address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// <p>Host UUID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// <p>Instance id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>id of the region where the host is located</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostRegionId")]
        public long? HostRegionId{ get; set; }

        /// <summary>
        /// <p>Host region</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostRegion")]
        public string HostRegion{ get; set; }

        /// <summary>
        /// <p>Cluster belonging project</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Project")]
        public ProjectInfo Project{ get; set; }

        /// <summary>
        /// <p>Cluster tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tags[] Tags{ get; set; }

        /// <summary>
        /// <p>Cluster ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>Cluster name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HostId", this.HostId);
            this.SetParamSimple(map, prefix + "HostIp", this.HostIp);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "DockerVersion", this.DockerVersion);
            this.SetParamSimple(map, prefix + "DockerFileSystemDriver", this.DockerFileSystemDriver);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "IsContainerd", this.IsContainerd);
            this.SetParamSimple(map, prefix + "MachineType", this.MachineType);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "HostRegionId", this.HostRegionId);
            this.SetParamSimple(map, prefix + "HostRegion", this.HostRegion);
            this.SetParamObj(map, prefix + "Project.", this.Project);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
        }
    }
}

