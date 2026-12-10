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

    public class DescribeClusterContainerDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Primary Account AppID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// <p>Container ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerId")]
        public string ContainerId{ get; set; }

        /// <summary>
        /// <p>Container startup CMD</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cmd")]
        public string Cmd{ get; set; }

        /// <summary>
        /// <p>Container creation time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Running state</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunStatus")]
        public string RunStatus{ get; set; }

        /// <summary>
        /// <p>Isolation status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateStatus")]
        public string IsolateStatus{ get; set; }

        /// <summary>
        /// <p>Number of critical risk events</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskEventCriticalCount")]
        [System.Obsolete]
        public long? RiskEventCriticalCount{ get; set; }

        /// <summary>
        /// <p>Number of high-risk events</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskEventHighCount")]
        [System.Obsolete]
        public long? RiskEventHighCount{ get; set; }

        /// <summary>
        /// <p>Number of medium-risk events</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskEventMiddleCount")]
        [System.Obsolete]
        public long? RiskEventMiddleCount{ get; set; }

        /// <summary>
        /// <p>Number of low-risk events</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskEventLowCount")]
        [System.Obsolete]
        public long? RiskEventLowCount{ get; set; }

        /// <summary>
        /// <p>Image name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// <p>Image ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>Image size.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageSize")]
        public string ImageSize{ get; set; }

        /// <summary>
        /// <p>Image creation time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCreateTime")]
        public string ImageCreateTime{ get; set; }

        /// <summary>
        /// <p>Node name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// <p>Node private network IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeInternalIP")]
        public string NodeInternalIP{ get; set; }

        /// <summary>
        /// <p>Node running status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeRunStatus")]
        public string NodeRunStatus{ get; set; }

        /// <summary>
        /// <p>Mount information list</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mounts")]
        public ContainerMountItem[] Mounts{ get; set; }

        /// <summary>
        /// <p>Network name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkName")]
        public string NetworkName{ get; set; }

        /// <summary>
        /// <p>Network mode</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkMode")]
        public string NetworkMode{ get; set; }

        /// <summary>
        /// <p>Network ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkId")]
        public string NetworkId{ get; set; }

        /// <summary>
        /// <p>Endpoint ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointId")]
        public string EndpointId{ get; set; }

        /// <summary>
        /// <p>Gateway address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gateway")]
        public string Gateway{ get; set; }

        /// <summary>
        /// <p>IPv4 address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPv4")]
        public string IPv4{ get; set; }

        /// <summary>
        /// <p>IPv6 address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPv6")]
        public string IPv6{ get; set; }

        /// <summary>
        /// <p>MAC address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MAC")]
        public string MAC{ get; set; }

        /// <summary>
        /// <p>Container name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerName")]
        public string ContainerName{ get; set; }

        /// <summary>
        /// <p>Node instance ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeInstanceId")]
        public string NodeInstanceId{ get; set; }

        /// <summary>
        /// <p>Node type of the container associated node</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }

        /// <summary>
        /// <p>Unique ID of the node associated with the container</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeUniqueID")]
        public string NodeUniqueID{ get; set; }

        /// <summary>
        /// <p>md5 value of the cluster ca certificate of the associated cluster and unique identifier of the cluster</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCaMD5")]
        public string ClusterCaMD5{ get; set; }

        /// <summary>
        /// <p>Whether the container image can be associated with records in the mirror repository</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableLinkImage")]
        public bool? EnableLinkImage{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "ContainerId", this.ContainerId);
            this.SetParamSimple(map, prefix + "Cmd", this.Cmd);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "RunStatus", this.RunStatus);
            this.SetParamSimple(map, prefix + "IsolateStatus", this.IsolateStatus);
            this.SetParamSimple(map, prefix + "RiskEventCriticalCount", this.RiskEventCriticalCount);
            this.SetParamSimple(map, prefix + "RiskEventHighCount", this.RiskEventHighCount);
            this.SetParamSimple(map, prefix + "RiskEventMiddleCount", this.RiskEventMiddleCount);
            this.SetParamSimple(map, prefix + "RiskEventLowCount", this.RiskEventLowCount);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "ImageSize", this.ImageSize);
            this.SetParamSimple(map, prefix + "ImageCreateTime", this.ImageCreateTime);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "NodeInternalIP", this.NodeInternalIP);
            this.SetParamSimple(map, prefix + "NodeRunStatus", this.NodeRunStatus);
            this.SetParamArrayObj(map, prefix + "Mounts.", this.Mounts);
            this.SetParamSimple(map, prefix + "NetworkName", this.NetworkName);
            this.SetParamSimple(map, prefix + "NetworkMode", this.NetworkMode);
            this.SetParamSimple(map, prefix + "NetworkId", this.NetworkId);
            this.SetParamSimple(map, prefix + "EndpointId", this.EndpointId);
            this.SetParamSimple(map, prefix + "Gateway", this.Gateway);
            this.SetParamSimple(map, prefix + "IPv4", this.IPv4);
            this.SetParamSimple(map, prefix + "IPv6", this.IPv6);
            this.SetParamSimple(map, prefix + "MAC", this.MAC);
            this.SetParamSimple(map, prefix + "ContainerName", this.ContainerName);
            this.SetParamSimple(map, prefix + "NodeInstanceId", this.NodeInstanceId);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamSimple(map, prefix + "NodeUniqueID", this.NodeUniqueID);
            this.SetParamSimple(map, prefix + "ClusterCaMD5", this.ClusterCaMD5);
            this.SetParamSimple(map, prefix + "EnableLinkImage", this.EnableLinkImage);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

