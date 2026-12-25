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

    public class EdrAlertDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Primary key ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>Tenant ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>Unique alert ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertId")]
        public string AlertId{ get; set; }

        /// <summary>
        /// <p>Alert category (English enum: VIRUS_TROJAN/ABNORMAL_LOGIN/HOST_BEHAVIOR/NETWORK_BEHAVIOR/LINK_ENGINE)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertCategory")]
        public string AlertCategory{ get; set; }

        /// <summary>
        /// <p>Alert subtype (English enum: MALWARE_FILE/MALWARE_PROCESS/RISK_LOGIN/BRUTE_FORCE/DNS/BASH/PRIV_ESCALATION/REVERSE_SHELL/NET_ATTACK/VUL_DEFENCE/MEMORY_SHELL_INJECT/MEMORY_SHELL_SCAN/MULTI_BEHAVIOR_ATTACK/ABNORMAL_K8S_API_REQUEST)</p><p>Enum values:</p><ul><li>MALWARE_FILE: Malicious file</li><li>MALWARE_PROCESS: Malicious process</li><li>RISK_LOGIN: Abnormal login</li><li>BRUTE_FORCE: Password cracking</li><li>MALICIOUS_REQUEST: Malicious request</li><li>HIGH_RISK_COMMAND: High-risk command</li><li>PRIVILEGE_ESCALATION: Local privilege escalation</li><li>REVERSE_SHELL: Reverse shell</li><li>NETWORK_ATTACK: Network attack</li><li>VUL_DEFENSE: Vulnerability defense</li><li>MEMORY_SHELL_INJECT: Memory shell injection</li><li>MEMORY_SHELL_SCAN: Memory shell scan</li><li>MULTI_BEHAVIOR_ATTACK: Multi-behavior attack</li><li>ABNORMAL_K8S_API_REQUEST: Abnormal K8s API request</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertSubType")]
        public string AlertSubType{ get; set; }

        /// <summary>
        /// <p>Associated rule ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// <p>Rule type: 0 - system rule, 1 - user-defined</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public long? RuleType{ get; set; }

        /// <summary>
        /// <p>Alert severity (English enum: CRITICAL/HIGH/MEDIUM/LOW/INFO)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// <p>Processing status (English enum: PENDING/PROCESSED/WHITELISTED/ISOLATED/CLEANED/IGNORED/ISOLATING/RESTORING/BLOCKED/DELETED)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>ATT&amp;CK attack phase</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackStage")]
        public string AttackStage{ get; set; }

        /// <summary>
        /// <p>Detection mode (English enum: PRECISE/BALANCED/DEEP)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectMode")]
        public string DetectMode{ get; set; }

        /// <summary>
        /// <p>Instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>Host UUID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// <p>Number of aggregated events</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventCount")]
        public long? EventCount{ get; set; }

        /// <summary>
        /// <p>Whether it is the paid edition</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsProVersion")]
        public long? IsProVersion{ get; set; }

        /// <summary>
        /// <p>Alert source (English enum: HOST/CONTAINER/K8S/CSIP)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertSource")]
        public string AlertSource{ get; set; }

        /// <summary>
        /// <p>Container image ID (reserved field, always an empty string)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>Container ID (reserved field, always an empty string)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerId")]
        public string ContainerId{ get; set; }

        /// <summary>
        /// <p>Cluster ID (reserved field, always an empty string)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>First discovery time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstDetectTime")]
        public string FirstDetectTime{ get; set; }

        /// <summary>
        /// <p>Latest discovery time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestDetectTime")]
        public string LatestDetectTime{ get; set; }

        /// <summary>
        /// <p>Rule name (rule enrichment)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// <p>Content type: md5/cmdline/dns/ip_inbound/ip_outbound/custom_file/process_network</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentType")]
        public string ContentType{ get; set; }

        /// <summary>
        /// <p>Instance name (asset enrichment)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>Public IP (asset enrichment)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// <p>Private IP (asset enrichment)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// <p>Alert details JSON string (parsed by the frontend through JSON.parse; empty value is &quot;{}&quot;)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>Alert name (Chinese and English names of the subtype)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertName")]
        public string AlertName{ get; set; }

        /// <summary>
        /// <p>Security Center tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CSIPTags")]
        public CSIPTag[] CSIPTags{ get; set; }

        /// <summary>
        /// <p>Hazard description (unified field that merges the original independent fields of each subtype)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HarmDesc")]
        public string HarmDesc{ get; set; }

        /// <summary>
        /// <p>Repair suggestion (unified field)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuggestScheme")]
        public string SuggestScheme{ get; set; }

        /// <summary>
        /// <p>Data source: vuldb/vdc/intel/default</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HarmDescSource")]
        public string HarmDescSource{ get; set; }

        /// <summary>
        /// <p>Unified threat intelligence tag (routes to different intelligence sources by subtype)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThreatTags")]
        public string[] ThreatTags{ get; set; }

        /// <summary>
        /// <p>Base64-decoded command (unique to the high-risk command subtype)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BashCmdDecoded")]
        public string BashCmdDecoded{ get; set; }

        /// <summary>
        /// <p>Vulnerability name (unique to the network attack subtype)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetVulName")]
        public string NetVulName{ get; set; }

        /// <summary>
        /// <p>CVE number (unique to the network attack subtype)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetCVEId")]
        public string NetCVEId{ get; set; }

        /// <summary>
        /// <p>Abnormal behavior (unique to the network attack subtype)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetAbnormalAction")]
        public string NetAbnormalAction{ get; set; }

        /// <summary>
        /// <p>IP intelligence information (not returned if empty)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPIntel")]
        public IPIntelInfo IPIntel{ get; set; }

        /// <summary>
        /// <p>Multi-behavior attack rule type classification: sequence/threshold/command</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiBehaviorDetectionMode")]
        public string MultiBehaviorDetectionMode{ get; set; }

        /// <summary>
        /// <p>Alert source description (derived by subtype, describing which engine/rule detected the alert)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceDesc")]
        public string SourceDesc{ get; set; }

        /// <summary>
        /// <p>Processing time parameter format: 2026-05-26 19:45:48</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>Source of the intelligence enrichment result (indicates whether external intelligence was successfully matched for this detail). Valid values: &quot;VDC&quot; / &quot;IPAnalysis&quot; / &quot;BreakingTI&quot; / empty string</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntelSource")]
        public string IntelSource{ get; set; }

        /// <summary>
        /// <p>Comprehensive analysis. Valid values: Malicious/Safe/Unknown</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Verdict")]
        public string Verdict{ get; set; }

        /// <summary>
        /// <p>Analysis basis</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerdictBasis")]
        public string VerdictBasis{ get; set; }

        /// <summary>
        /// <p>Virus name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusName")]
        public string VirusName{ get; set; }

        /// <summary>
        /// <p>Virus family</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusFamily")]
        public string VirusFamily{ get; set; }

        /// <summary>
        /// <p>NetResponsePayload response packet (Base64-encoded string)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetResponsePayload")]
        public string NetResponsePayload{ get; set; }

        /// <summary>
        /// <p>Service process information (Base64-encoded JSON string)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetSvcPs")]
        public string NetSvcPs{ get; set; }

        /// <summary>
        /// <p>Container name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerName")]
        public string ContainerName{ get; set; }

        /// <summary>
        /// <p>Container image name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// <p>Cluster name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// <p>Container running status (raw enum values: RUNNING/PAUSED/STOPPED..., mapped by the frontend)</p><p>Enum values:</p><ul><li>RUNNING: Running</li><li>PAUSED: Paused</li><li>STOPPED: Stopped</li><li>CREATED: Created</li><li>DESTROYED: Destroyed</li><li>RESTARTING: Restarting</li><li>REMOVING: Migrating</li><li>DEAD: DEAD</li><li>UNKNOWN: Unknown</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunStatus")]
        public string RunStatus{ get; set; }

        /// <summary>
        /// <p>POD name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodName")]
        public string PodName{ get; set; }

        /// <summary>
        /// <p>POD IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodIp")]
        public string PodIp{ get; set; }

        /// <summary>
        /// <p>Namespace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>POD workload type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodWorkloadType")]
        public string PodWorkloadType{ get; set; }

        /// <summary>
        /// <p>md5 of the cluster ca certificate</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCaMD5")]
        public string ClusterCaMD5{ get; set; }

        /// <summary>
        /// <p>Unique POD id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodUniqueId")]
        public string PodUniqueId{ get; set; }

        /// <summary>
        /// <p>Name of the application vulnerability/attack type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RaspAttackType")]
        public string RaspAttackType{ get; set; }

        /// <summary>
        /// <p>Display name of the Java memory shell type. Returned only for MEMORY_SHELL_SCAN.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemshellTypeName")]
        public string MemshellTypeName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AlertId", this.AlertId);
            this.SetParamSimple(map, prefix + "AlertCategory", this.AlertCategory);
            this.SetParamSimple(map, prefix + "AlertSubType", this.AlertSubType);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "AttackStage", this.AttackStage);
            this.SetParamSimple(map, prefix + "DetectMode", this.DetectMode);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "EventCount", this.EventCount);
            this.SetParamSimple(map, prefix + "IsProVersion", this.IsProVersion);
            this.SetParamSimple(map, prefix + "AlertSource", this.AlertSource);
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "ContainerId", this.ContainerId);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "FirstDetectTime", this.FirstDetectTime);
            this.SetParamSimple(map, prefix + "LatestDetectTime", this.LatestDetectTime);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "ContentType", this.ContentType);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "AlertName", this.AlertName);
            this.SetParamArrayObj(map, prefix + "CSIPTags.", this.CSIPTags);
            this.SetParamSimple(map, prefix + "HarmDesc", this.HarmDesc);
            this.SetParamSimple(map, prefix + "SuggestScheme", this.SuggestScheme);
            this.SetParamSimple(map, prefix + "HarmDescSource", this.HarmDescSource);
            this.SetParamArraySimple(map, prefix + "ThreatTags.", this.ThreatTags);
            this.SetParamSimple(map, prefix + "BashCmdDecoded", this.BashCmdDecoded);
            this.SetParamSimple(map, prefix + "NetVulName", this.NetVulName);
            this.SetParamSimple(map, prefix + "NetCVEId", this.NetCVEId);
            this.SetParamSimple(map, prefix + "NetAbnormalAction", this.NetAbnormalAction);
            this.SetParamObj(map, prefix + "IPIntel.", this.IPIntel);
            this.SetParamSimple(map, prefix + "MultiBehaviorDetectionMode", this.MultiBehaviorDetectionMode);
            this.SetParamSimple(map, prefix + "SourceDesc", this.SourceDesc);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "IntelSource", this.IntelSource);
            this.SetParamSimple(map, prefix + "Verdict", this.Verdict);
            this.SetParamSimple(map, prefix + "VerdictBasis", this.VerdictBasis);
            this.SetParamSimple(map, prefix + "VirusName", this.VirusName);
            this.SetParamSimple(map, prefix + "VirusFamily", this.VirusFamily);
            this.SetParamSimple(map, prefix + "NetResponsePayload", this.NetResponsePayload);
            this.SetParamSimple(map, prefix + "NetSvcPs", this.NetSvcPs);
            this.SetParamSimple(map, prefix + "ContainerName", this.ContainerName);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "RunStatus", this.RunStatus);
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamSimple(map, prefix + "PodIp", this.PodIp);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "PodWorkloadType", this.PodWorkloadType);
            this.SetParamSimple(map, prefix + "ClusterCaMD5", this.ClusterCaMD5);
            this.SetParamSimple(map, prefix + "PodUniqueId", this.PodUniqueId);
            this.SetParamSimple(map, prefix + "RaspAttackType", this.RaspAttackType);
            this.SetParamSimple(map, prefix + "MemshellTypeName", this.MemshellTypeName);
        }
    }
}

