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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class MountInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>File system ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// <p>Mount target ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountTargetId")]
        public string MountTargetId{ get; set; }

        /// <summary>
        /// <p>Mount target IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpAddress")]
        public string IpAddress{ get; set; }

        /// <summary>
        /// <p>Mount root directory</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FSID")]
        public string FSID{ get; set; }

        /// <summary>
        /// <p>Mount target status. Creating: Creating; available: Running; <br>Deleting: Deleting; <br>create_failed: Failed to create.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifeCycleState")]
        public string LifeCycleState{ get; set; }

        /// <summary>
        /// <p>Network type. Valid values: VPC and CCN.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInterface")]
        public string NetworkInterface{ get; set; }

        /// <summary>
        /// <p>VPC ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>VPC name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// <p>Subnet Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>Subnet name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetName")]
        public string SubnetName{ get; set; }

        /// <summary>
        /// <p>CCN ID used by CFS Turbo</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnID")]
        public string CcnID{ get; set; }

        /// <summary>
        /// <p>Subnet used by CFS Turbo in CCN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrBlock")]
        public string CidrBlock{ get; set; }

        /// <summary>
        /// <p>List of occupied user IPs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerList")]
        public string[] ServerList{ get; set; }

        /// <summary>
        /// <p>Whether more than 200 IPs are occupied</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerListTruncated")]
        public bool? ServerListTruncated{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "MountTargetId", this.MountTargetId);
            this.SetParamSimple(map, prefix + "IpAddress", this.IpAddress);
            this.SetParamSimple(map, prefix + "FSID", this.FSID);
            this.SetParamSimple(map, prefix + "LifeCycleState", this.LifeCycleState);
            this.SetParamSimple(map, prefix + "NetworkInterface", this.NetworkInterface);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "SubnetName", this.SubnetName);
            this.SetParamSimple(map, prefix + "CcnID", this.CcnID);
            this.SetParamSimple(map, prefix + "CidrBlock", this.CidrBlock);
            this.SetParamArraySimple(map, prefix + "ServerList.", this.ServerList);
            this.SetParamSimple(map, prefix + "ServerListTruncated", this.ServerListTruncated);
        }
    }
}

