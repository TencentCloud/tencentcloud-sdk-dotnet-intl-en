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

namespace TencentCloud.Tdmysql.V20211122.Models
{
    using System.Collections.Generic;

    public class DescribeDBInstanceDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Instance name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>Region</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>Character type vpcid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>Character type subnetid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>Create an instance version</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateVersion")]
        public string CreateVersion{ get; set; }

        /// <summary>
        /// <p>Subnet IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }

        /// <summary>
        /// <p>Subnet port</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vport")]
        public long? Vport{ get; set; }

        /// <summary>
        /// <p>Instance status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Node disk capacity (unit: GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disk")]
        public long? Disk{ get; set; }

        /// <summary>
        /// <p>Number of storage nodes</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageNodeNum")]
        public long? StorageNodeNum{ get; set; }

        /// <summary>
        /// <p>Initialize instance parameters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitParams")]
        public InstanceParam[] InitParams{ get; set; }

        /// <summary>
        /// <p>Instance tag information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTags")]
        public ResourceTag[] ResourceTags{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Number of storage node replicas</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Replications")]
        public long? Replications{ get; set; }

        /// <summary>
        /// <p>Number of replicas</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullReplications")]
        public long? FullReplications{ get; set; }

        /// <summary>
        /// <p>Character set</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CharSet")]
        public string CharSet{ get; set; }

        /// <summary>
        /// <p>Node information</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Node")]
        public NodeInfo[] Node{ get; set; }

        /// <summary>
        /// <p>Region of the instance</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>Instance specification</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecCode")]
        public string SpecCode{ get; set; }

        /// <summary>
        /// <p>Instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>Status description in Chinese of the instance</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDesc")]
        public string StatusDesc{ get; set; }

        /// <summary>
        /// <p>CPU cores of the storage node</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageNodeCpu")]
        public long? StorageNodeCpu{ get; set; }

        /// <summary>
        /// <p>Storage node memory size</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageNodeMem")]
        public long? StorageNodeMem{ get; set; }

        /// <summary>
        /// <p>Renewal flag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public long? RenewFlag{ get; set; }

        /// <summary>
        /// <p>Payment mode, 0 pay-as-you-go, 1 prepaid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// <p>Expiration time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireAt")]
        public string ExpireAt{ get; set; }

        /// <summary>
        /// <p>Isolation time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolatedAt")]
        public string IsolatedAt{ get; set; }

        /// <summary>
        /// <p>Instance Architecture Type, separate: decoupled architecture; hybrid: peer-to-peer architecture</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>Disk Type, CLOUD_HSSD enhanced SSD, CLOUD_TCS local SSD disk</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// <p>List of instance node availability zones. Zones[0] refers to the primary AZ</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zones")]
        public string[] Zones{ get; set; }

        /// <summary>
        /// <p>Disk usage of the largest node</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskUsage")]
        public long? DiskUsage{ get; set; }

        /// <summary>
        /// <p>Whether binlog is enabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BinlogStatus")]
        public long? BinlogStatus{ get; set; }

        /// <summary>
        /// <p>az mode. 1: Single az 2: Multi-az non-primary az mode 3: Multi-az primary az mode</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AZMode")]
        public long? AZMode{ get; set; }

        /// <summary>
        /// <p>Disaster recovery flag. 1: No disaster recovery relationship; 2: Primary instance for disaster recovery; 3: Disaster Recovery Standby Instance</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandbyFlag")]
        public long? StandbyFlag{ get; set; }

        /// <summary>
        /// <p>cdc node type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BinlogType")]
        public string BinlogType{ get; set; }

        /// <summary>
        /// <p>1 means supported, 0 means unsupported</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimingModifyInstanceFlag")]
        public long? TimingModifyInstanceFlag{ get; set; }

        /// <summary>
        /// <p>cpu cores of the columnar node</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnarNodeCpu")]
        public long? ColumnarNodeCpu{ get; set; }

        /// <summary>
        /// <p>Columnar node memory size</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnarNodeMem")]
        public long? ColumnarNodeMem{ get; set; }

        /// <summary>
        /// <p>Number of columnar nodes</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnarNodeNum")]
        public long? ColumnarNodeNum{ get; set; }

        /// <summary>
        /// <p>Columnar node disk size</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnarNodeDisk")]
        public long? ColumnarNodeDisk{ get; set; }

        /// <summary>
        /// <p>Columnar node disk type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnarNodeStorageType")]
        public string ColumnarNodeStorageType{ get; set; }

        /// <summary>
        /// <p>Columnar node specification</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnarNodeSpecCode")]
        public string ColumnarNodeSpecCode{ get; set; }

        /// <summary>
        /// <p>Columnar storage vip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnarVip")]
        public string ColumnarVip{ get; set; }

        /// <summary>
        /// <p>Columnar vport</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnarVport")]
        public long? ColumnarVport{ get; set; }

        /// <summary>
        /// <p>Whether the instance supports columnar storage</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportColumnar")]
        public bool? IsSupportColumnar{ get; set; }

        /// <summary>
        /// <p>Instance type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceCategory")]
        public long? InstanceCategory{ get; set; }

        /// <summary>
        /// <p>Compatible mode</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLMode")]
        public string SQLMode{ get; set; }

        /// <summary>
        /// <p>Whether modification of the number of replicas is supported</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSwitchFullReplicationsEnable")]
        public bool? IsSwitchFullReplicationsEnable{ get; set; }

        /// <summary>
        /// <p>Instance type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceMode")]
        public string InstanceMode{ get; set; }

        /// <summary>
        /// <p>dumper vip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DumperVip")]
        public string DumperVip{ get; set; }

        /// <summary>
        /// <p>dumper vport</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DumperVport")]
        public long? DumperVport{ get; set; }

        /// <summary>
        /// <p>ccu adjustment range of the svls instance</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScaleConfig")]
        public AutoScalingConfig AutoScaleConfig{ get; set; }

        /// <summary>
        /// <p>Parameter template id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// <p>Parameter template name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>Instance analysis engine mode</p><p>Enumeration value:</p><ul><li>libra: LibraDB analysis engine instance</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisMode")]
        public string AnalysisMode{ get; set; }

        /// <summary>
        /// <p>Analysis engine instance relationship</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisRelationInfos")]
        public AnalysisRelationInfo[] AnalysisRelationInfos{ get; set; }

        /// <summary>
        /// <p>Analysis engine instance info</p><p>Cpu, Memory, and Disk reuse top-level fields</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisInstanceInfo")]
        public AnalysisInstanceInfo AnalysisInstanceInfo{ get; set; }

        /// <summary>
        /// <p>Maintenance window configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaintenanceWindow")]
        public MaintenanceWindowInfo MaintenanceWindow{ get; set; }

        /// <summary>
        /// <p>Whether transparent encryption is enabled. 0: not enabled; 1: enabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionEnable")]
        public long? EncryptionEnable{ get; set; }

        /// <summary>
        /// <p>Real use kms region for subsequent calls to the kms service</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionKmsRegion")]
        public string EncryptionKmsRegion{ get; set; }

        /// <summary>
        /// <p>serverless automatic configuration adjustment configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScaleConfigs")]
        public AutoScalingConfig[] AutoScaleConfigs{ get; set; }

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
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "CreateVersion", this.CreateVersion);
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
            this.SetParamSimple(map, prefix + "Vport", this.Vport);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Disk", this.Disk);
            this.SetParamSimple(map, prefix + "StorageNodeNum", this.StorageNodeNum);
            this.SetParamArrayObj(map, prefix + "InitParams.", this.InitParams);
            this.SetParamArrayObj(map, prefix + "ResourceTags.", this.ResourceTags);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Replications", this.Replications);
            this.SetParamSimple(map, prefix + "FullReplications", this.FullReplications);
            this.SetParamSimple(map, prefix + "CharSet", this.CharSet);
            this.SetParamArrayObj(map, prefix + "Node.", this.Node);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "SpecCode", this.SpecCode);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "StatusDesc", this.StatusDesc);
            this.SetParamSimple(map, prefix + "StorageNodeCpu", this.StorageNodeCpu);
            this.SetParamSimple(map, prefix + "StorageNodeMem", this.StorageNodeMem);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "ExpireAt", this.ExpireAt);
            this.SetParamSimple(map, prefix + "IsolatedAt", this.IsolatedAt);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamArraySimple(map, prefix + "Zones.", this.Zones);
            this.SetParamSimple(map, prefix + "DiskUsage", this.DiskUsage);
            this.SetParamSimple(map, prefix + "BinlogStatus", this.BinlogStatus);
            this.SetParamSimple(map, prefix + "AZMode", this.AZMode);
            this.SetParamSimple(map, prefix + "StandbyFlag", this.StandbyFlag);
            this.SetParamSimple(map, prefix + "BinlogType", this.BinlogType);
            this.SetParamSimple(map, prefix + "TimingModifyInstanceFlag", this.TimingModifyInstanceFlag);
            this.SetParamSimple(map, prefix + "ColumnarNodeCpu", this.ColumnarNodeCpu);
            this.SetParamSimple(map, prefix + "ColumnarNodeMem", this.ColumnarNodeMem);
            this.SetParamSimple(map, prefix + "ColumnarNodeNum", this.ColumnarNodeNum);
            this.SetParamSimple(map, prefix + "ColumnarNodeDisk", this.ColumnarNodeDisk);
            this.SetParamSimple(map, prefix + "ColumnarNodeStorageType", this.ColumnarNodeStorageType);
            this.SetParamSimple(map, prefix + "ColumnarNodeSpecCode", this.ColumnarNodeSpecCode);
            this.SetParamSimple(map, prefix + "ColumnarVip", this.ColumnarVip);
            this.SetParamSimple(map, prefix + "ColumnarVport", this.ColumnarVport);
            this.SetParamSimple(map, prefix + "IsSupportColumnar", this.IsSupportColumnar);
            this.SetParamSimple(map, prefix + "InstanceCategory", this.InstanceCategory);
            this.SetParamSimple(map, prefix + "SQLMode", this.SQLMode);
            this.SetParamSimple(map, prefix + "IsSwitchFullReplicationsEnable", this.IsSwitchFullReplicationsEnable);
            this.SetParamSimple(map, prefix + "InstanceMode", this.InstanceMode);
            this.SetParamSimple(map, prefix + "DumperVip", this.DumperVip);
            this.SetParamSimple(map, prefix + "DumperVport", this.DumperVport);
            this.SetParamObj(map, prefix + "AutoScaleConfig.", this.AutoScaleConfig);
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "AnalysisMode", this.AnalysisMode);
            this.SetParamArrayObj(map, prefix + "AnalysisRelationInfos.", this.AnalysisRelationInfos);
            this.SetParamObj(map, prefix + "AnalysisInstanceInfo.", this.AnalysisInstanceInfo);
            this.SetParamObj(map, prefix + "MaintenanceWindow.", this.MaintenanceWindow);
            this.SetParamSimple(map, prefix + "EncryptionEnable", this.EncryptionEnable);
            this.SetParamSimple(map, prefix + "EncryptionKmsRegion", this.EncryptionKmsRegion);
            this.SetParamArrayObj(map, prefix + "AutoScaleConfigs.", this.AutoScaleConfigs);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

